namespace AddisEats.Api.Services;

// Code that charges money depends on this interface,
// never on TeleBirr or CBE Birr directly.
public interface IPaymentProvider
{
    bool Charge(string phone, decimal amountEtb);
}
