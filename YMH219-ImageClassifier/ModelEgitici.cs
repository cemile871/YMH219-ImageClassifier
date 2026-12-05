using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Vision;

namespace YMH219_ImageClassifier
{
    public class GoruntuVerisi
    {
        [VectorType]
        public byte[] Image { get; set; } = Array.Empty<byte>();

        public string Label { get; set; } = "";
    }

    public class TahminSonucu
    {
        [ColumnName("PredictedLabel")]
        public string Kategori { get; set; } = "";

        public float[] Score { get; set; } = Array.Empty<float>();
    }

    public class ModelEgitici
    {
        private readonly MLContext mlContext = new MLContext(seed: 42);

        public static byte[] GoruntuOku(string dosya)
        {
            using var resim = Image.FromFile(dosya);
            using var bellek = new MemoryStream();

            resim.Save(bellek, ImageFormat.Jpeg);

            return bellek.ToArray();
        }

        public void Egit(string veriKlasoru, string modelYolu)
        {
            if (!Directory.Exists(veriKlasoru))
                throw new DirectoryNotFoundException(
                    "Dataset klasörü bulunamadı.");

            var veriler = new List<GoruntuVerisi>();

            foreach (string klasor in Directory.GetDirectories(veriKlasoru))
            {
                string kategori = Path.GetFileName(klasor);

                foreach (string dosya in Directory.GetFiles(klasor, "*.jpg"))
                {
                    try
                    {
                        veriler.Add(new GoruntuVerisi
                        {
                            Image = GoruntuOku(dosya),
                            Label = kategori
                        });
                    }
                    catch
                    {
                        // Bozuk görüntüler atlanır.
                    }
                }
            }

            if (veriler.Count < 20)
                throw new Exception("Yeterli eğitim verisi yok.");

            var kategoriler = new HashSet<string>();

            foreach (var veriSatiri in veriler)
                kategoriler.Add(veriSatiri.Label);

            if (kategoriler.Count < 2)
                throw new Exception("En az iki kategori gereklidir.");

            IDataView veri = mlContext.Data.LoadFromEnumerable(veriler);

            veri = mlContext.Data.ShuffleRows(veri);

            var hazirlama = mlContext.Transforms.Conversion
                .MapValueToKey("LabelKey", "Label")
                .Fit(veri);

            var hazirVeri = hazirlama.Transform(veri);

            var ayrim = mlContext.Data.TrainTestSplit(
                hazirVeri, testFraction: 0.2);

            var secenekler = new ImageClassificationTrainer.Options
            {
                FeatureColumnName = "Image",
                LabelColumnName = "LabelKey",
                Arch = ImageClassificationTrainer.Architecture.MobilenetV2,
                Epoch = 10,
                BatchSize = 10,
                LearningRate = 0.01f,
                ValidationSet = ayrim.TestSet,
                MetricsCallback = m => Console.WriteLine(m)
            };

            var pipeline = mlContext.MulticlassClassification.Trainers
                .ImageClassification(secenekler)
                .Append(mlContext.Transforms.Conversion
                    .MapKeyToValue("PredictedLabel"));

            var model = pipeline.Fit(ayrim.TrainSet);

            var sonModel = hazirlama.Append(model);

            mlContext.Model.Save(
                sonModel, veri.Schema, modelYolu);
        }
    }
}