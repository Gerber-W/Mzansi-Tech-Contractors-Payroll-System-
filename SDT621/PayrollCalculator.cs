namespace MzansiTechContractorsPayrollSystem;

public static class PayrollCalculator
{
    public const decimal HourlyRate = 950.00m;
    public const decimal UifRate = 0.01m;
    public const decimal MembershipRate = 0.13m;
    public const decimal DependentAllowanceRate = 0.0575m;
    public const decimal PayeRate = 0.25m;

    public static PayrollCalculationResult Calculate(decimal hoursWorked, int dependents)
    {
        var grossPay = hoursWorked * HourlyRate;
        var uifDeduction = grossPay * UifRate;
        var taxablePay = Math.Max(0m, grossPay - (grossPay * DependentAllowanceRate * dependents));
        var payeDeduction = taxablePay * PayeRate;
        var membershipFee = grossPay * MembershipRate;
        var totalDeductions = uifDeduction + payeDeduction + membershipFee;
        var netPay = grossPay - totalDeductions;

        return new PayrollCalculationResult(
            grossPay,
            uifDeduction,
            taxablePay,
            payeDeduction,
            membershipFee,
            totalDeductions,
            netPay);
    }
}

public sealed record PayrollCalculationResult(
    decimal GrossPay,
    decimal UifDeduction,
    decimal TaxablePay,
    decimal PayeDeduction,
    decimal MembershipFee,
    decimal TotalDeductions,
    decimal NetPay);