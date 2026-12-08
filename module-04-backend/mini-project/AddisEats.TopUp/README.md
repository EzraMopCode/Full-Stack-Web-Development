# AddisEats.TopUp

A .NET console application that processes five TeleBirr top-ups in a single run, validates all monetary inputs safely with `decimal.TryParse`, calculates network and high-value bonuses, and prints an aligned summary table with a grand total.

## Bonus Rules
- **Ethio Telecom**: `5%` bonus (`0.05m`)
- **Safaricom**: `3%` bonus (`0.03m`)
- **Other**: `0%` bonus (`0m`)
- **High-Value Bonus**: `+20.00 ETB` added to any top-up of `1,000.00 ETB` or more.

## Validation
- Rejects non-numeric input, amounts `<= 0 ETB`, and amounts `> 5,000 ETB`.
- Uses `decimal` with `m` literals throughout (no `double`).

## Run
```bash
dotnet run --project module-04-backend/mini-project/AddisEats.TopUp/AddisEats.TopUp.csproj
```
