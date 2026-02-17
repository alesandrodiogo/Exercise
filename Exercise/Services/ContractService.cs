

using Exercise.Entities;

namespace Exercise.Services;

class ContractService
{
    private IPaypalTaxService _paypalTaxService;

    public ContractService(IPaypalTaxService paypalTaxService)
    {
        _paypalTaxService = paypalTaxService;
    }
    public void ProcessContract(Contract contract, int months)
    {
        double basicQuota = contract.TotalValue / months;
        for (int i = 1; i <= months; i++)
        {
            // monthly interest: 1% per month multiplied by month index
            double interest = basicQuota * 0.01 * i;
            double installmentValue = basicQuota + interest;
            // apply PayPal tax as a percentage of the installment amount
            double fee = _paypalTaxService.Tax(installmentValue);
            double finalValue = installmentValue + fee;
            DateTime dueDate = contract.Date.AddMonths(i);
            contract.Installments.Add(new Installment(dueDate, finalValue));
        }
    }
}
