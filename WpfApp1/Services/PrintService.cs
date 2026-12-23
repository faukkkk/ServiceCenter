using ServiceCenter.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;

namespace ServiceCenter.Services
{
    public class PrintService : IPrintService
    {
        public void PrintReceipt(Order order)
            => Print(BuildDocument(order, "КВИТАНЦИЯ О ПРИЁМЕ УСТРОЙСТВА", false), $"Квитанция №{order.Id}");

        public void PrintAct(Order order)
            => Print(BuildDocument(order, "АКТ ВЫПОЛНЕННЫХ РАБОТ", true), $"Акт №{order.Id}");

        private static void Print(FlowDocument doc, string job)
        {
            var pd = new PrintDialog();
            if (pd.ShowDialog() == true)
            {
                doc.PageHeight = pd.PrintableAreaHeight;
                doc.PageWidth = pd.PrintableAreaWidth;
                pd.PrintDocument(((IDocumentPaginatorSource)doc).DocumentPaginator, job);
            }
        }

        private static FlowDocument BuildDocument(Order order, string title, bool withParts)
        {
            var doc = new FlowDocument { FontSize = 12 };
            doc.Blocks.Add(new Paragraph(new Run(title))
            {
                FontSize = 16,
                FontWeight = FontWeights.Bold,
                TextAlignment = TextAlignment.Center
            });
            doc.Blocks.Add(new Paragraph(new Run($"Заказ №{order.Id} от {order.AcceptedAt:dd.MM.yyyy}")));
            doc.Blocks.Add(new Paragraph(new Run($"Мастер: ID {order.MasterId}")));
            doc.Blocks.Add(new Paragraph(new Run($"Неисправность: {order.Description}")));

            if (withParts)
            {
                doc.Blocks.Add(new Paragraph(new Run("Использованные запчасти:")) { FontWeight = FontWeights.Bold });
                foreach (var kv in order.PartQuantities)
                    doc.Blocks.Add(new Paragraph(new Run($"Запчасть ID {kv.Key} — {kv.Value} шт.")));
                doc.Blocks.Add(new Paragraph(new Run($"Итого: {order.TotalCost:F2} ₽")) { FontWeight = FontWeights.Bold });
            }
            doc.Blocks.Add(new Paragraph(new Run("Подпись: ________________")));
            return doc;
        }
    }
}
