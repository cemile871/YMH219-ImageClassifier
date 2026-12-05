using System;
using System.IO;
using Microsoft.ML;

namespace YMH219_ImageClassifier
{
    public class ModelTahmin
    {
        public TahminSonucu TahminEt(
            string modelYolu, string goruntuYolu)
        {
            if (!File.Exists(modelYolu))
                throw new FileNotFoundException(
                    "Model bulunamadı. Önce modeli eğitiniz.");

            if (!File.Exists(goruntuYolu))
                throw new FileNotFoundException(
                    "Görüntü dosyası bulunamadı.");

            MLContext mlContext = new MLContext();

            var model = mlContext.Model.Load(
                modelYolu, out _);

            using var tahminMotoru = mlContext.Model
                .CreatePredictionEngine<GoruntuVerisi, TahminSonucu>(
                    model);

            var girdi = new GoruntuVerisi
            {
                Image = ModelEgitici.GoruntuOku(goruntuYolu),
                Label = ""
            };

            return tahminMotoru.Predict(girdi);
        }
    }
}