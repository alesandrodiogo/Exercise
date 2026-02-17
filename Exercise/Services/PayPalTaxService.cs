

namespace Exercise.Services;

class PayPalTaxService : IPaypalTaxService
{
    public double Tax(double amount)
    {
        // return 2% fee of the provided amount
        return amount * 0.02;
    }
}
