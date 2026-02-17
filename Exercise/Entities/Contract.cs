

namespace Exercise.Entities;
using System.Linq;

class Contract
{
    public int Number { get; set; }
    public DateTime Date { get; set; }
    public double TotalValue { get; set; }
    public List<Installment> Installments { get; set; } = new List<Installment>();

    public Contract(int number, DateTime date, double totalValue)
    {
        Number = number;
        Date = date;
        TotalValue = totalValue;
    }

    public override string ToString()
    {
        return ""
            + "Installments: \n"
                + string.Join("\n", Installments.Select(i => $"{i.DueDate:dd/MM/yyyy} - {i.Amount:F2}"));
    }
}
