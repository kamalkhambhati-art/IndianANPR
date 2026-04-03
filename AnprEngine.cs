using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using YoloDotNet;
using YoloDotNet.Enums;
using YoloDotNet.Models;
using OpenCvSharp;
using Tesseract;
using System.Text.RegularExpressions;

namespace IndianANPR
{
    /// <summary>
    /// Represents the final Output from our engine
    /// </summary>
    public class DetectionResult
    {
        // The boundary showing where the plate is on the image
        public System.Drawing.Rectangle BoundingBox { get; set; }
        // The text decoded via OCR
        public string PlateText { get; set; } = string.Empty;
    }

    public class AnprEngine : IDisposable
    {
        private Yolo _yoloEngine;
        private TesseractEngine _tesseractEngine;

        /// <summary>
        /// Purpose: Constructor initializes the required engines for Object Detection (YOLO) and Text Recognition (Tesseract).
        /// Logic: We look for the Yolo model (best.onnx) and OCR model (eng.traineddata) in the run directory.
        /// If found, we load them into memory so they are ready continuously without reloading per frame.
        /// Normal Programmers take note: Keeping models loaded in memory prevents massive lag each time a user clicks 'Start'.
        /// </summary>
        public AnprEngine()
        {
            try
            {
                // 1. Initialize YOLO Engine
                // Make sure best.onnx is located at the execute path
                if (!File.Exists("best.onnx"))
                    throw new FileNotFoundException("Could not find the YOLO model 'best.onnx' in the output directory.");

                _yoloEngine = new Yolo(new YoloOptions
                {
                    OnnxModel = "best.onnx",
                    ModelType = ModelType.ObjectDetection, 
                    Cuda = false,
                    PrimeGpu = false
                });

                // 2. Initialize Tesseract OCR Engine
                // Needs a folder "tessdata" containing "eng.traineddata"
                if (!Directory.Exists("tessdata") || !File.Exists(@"tessdata\eng.traineddata"))
                    throw new FileNotFoundException("Tesseract OCR data missing. Ensure 'tessdata/eng.traineddata' exists.");

                _tesseractEngine = new TesseractEngine(@"tessdata", "eng", EngineMode.Default);
                
                // Since license plates are single blocks of text, setting PageSegmentMode helps accuracy
                // psm 7 means "Treat the image as a single text line"
                _tesseractEngine.DefaultPageSegMode = PageSegMode.SingleLine;
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to initialize engines: {ex.Message}");
            }
        }

        /// <summary>
        /// Purpose: Processes a raw image, finds all plates, crops them, reads the text, and returns a modified image with boxes + results.
        /// Logic:
        /// 1. Run YOLO to get standard bounding coordinates.
        /// 2. For each coordinate, crop a picture from the original OpenCvSharp format.
        /// 3. Pass the crop to the Tesseract engine.
        /// 4. Clean up the text via Regex.
        /// 5. Draw a bounding box for UI mapping.
        /// </summary>
        public (Bitmap ModifedImage, List<DetectionResult> Results) ProcessImage(string imagePath)
        {
            var detectedResults = new List<DetectionResult>();

            // 1. Read input image using OpenCvSharp
            using var originalImageMat = Cv2.ImRead(imagePath);
            if (originalImageMat.Empty()) throw new Exception("Failed to load image at " + imagePath);

            // 2. Run object detection via YoloDotNet
            using var skImage = SkiaSharp.SKImage.FromEncodedData(imagePath);
            var yoloDetections = _yoloEngine.RunObjectDetection(skImage);

            // 3. Process every box detected. Since custom plate models only output "license_plate", we don't strictly filter classes.
            foreach (var detection in yoloDetections)
            {
                // Grab the box location. (We ensure they fit inside the image limits using Math.Clamp, avoiding crashes for edge boxes)
                int x = Math.Max(0, (int)detection.BoundingBox.Left);
                int y = Math.Max(0, (int)detection.BoundingBox.Top);
                int w = Math.Min(originalImageMat.Width - x, (int)detection.BoundingBox.Width);
                int h = Math.Min(originalImageMat.Height - y, (int)detection.BoundingBox.Height);

                var cvRect = new OpenCvSharp.Rect(x, y, w, h);
                string recognizedText = "";

                // 4. Crop image specific to the plate box to focus OCR
                using (var plateCropMat = new Mat(originalImageMat, cvRect))
                {
                    // Convert color to grayscale as OCR operates best without color data scattering focus
                    using var grayMat = new Mat();
                    Cv2.CvtColor(plateCropMat, grayMat, ColorConversionCodes.BGR2GRAY);
                    // Standard threshold to snap background to white / text to black 
                    // (sometimes OTSU creates better separation under different lightings)
                    Cv2.Threshold(grayMat, grayMat, 0, 255, ThresholdTypes.Binary | ThresholdTypes.Otsu);

                    // Convert to Bytes for Tesseract memory loading (.bmp is lossless and lightweight)
                    Cv2.ImEncode(".bmp", grayMat, out byte[] bmpBytes);
                    
                    // 5. OCR Execution
                    using (var pixToOcr = Pix.LoadFromMemory(bmpBytes))
                    {
                        using var page = _tesseractEngine.Process(pixToOcr);
                        string rawText = page.GetText();
                        // Clean noise using regex: remove anything that isn't A-Z or a Number
                        recognizedText = Regex.Replace(rawText, @"[^A-Z0-9]", "");
                    }
                }

                // Append the detected string and box to the results list
                detectedResults.Add(new DetectionResult
                {
                    BoundingBox = new System.Drawing.Rectangle(x, y, w, h),
                    PlateText = recognizedText.Trim()
                });

                // 6. Draw a shiny red box around the plate on the master image to return to user
                Cv2.Rectangle(originalImageMat, cvRect, Scalar.Red, 3);
            }

            // Convert to a C# standard Bitmap object, so normal WinForms PictureBox can bind to it
            Bitmap outputImg = FileToBitmapSafe(originalImageMat);
            return (outputImg, detectedResults);
        }

        /// <summary>
        /// Purpose: Helper function to accurately map an OpenCV Mat back to standard C# System.Drawing.Bitmap.
        /// Logic: Encode to memory, map to raw Stream and instance Bitmap. 
        /// </summary>
        private Bitmap FileToBitmapSafe(Mat openCvMat)
        {
            Cv2.ImEncode(".bmp", openCvMat, out byte[] bmpBuf);
            using var ms = new MemoryStream(bmpBuf);
            return new Bitmap(ms);
        }

        public void Dispose()
        {
            _yoloEngine?.Dispose();
            _tesseractEngine?.Dispose();
        }
    }
}
