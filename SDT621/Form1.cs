using System.Globalization;

namespace MzansiTechContractorsPayrollSystem;

public partial class Form1 : Form
{
    private const int MaxDependents = 10;
    private static readonly CultureInfo SouthAfricaCulture = CultureInfo.GetCultureInfo("en-ZA");

    public Form1()
    {
        InitializeComponent();
    }

    private void btnCalculatePay_Click(object sender, EventArgs e)
    {
        if (!TryGetPayrollInputs(out var contractorName, out var hoursWorked, out var dependents))
        {
            return;
        }

        var payroll = PayrollCalculator.Calculate(hoursWorked, dependents);

        txtContractorName.Text = contractorName;
        txtGrossPay.Text = FormatCurrency(payroll.GrossPay);
        txtUifDeduction.Text = FormatCurrency(payroll.UifDeduction);
        txtPayeDeduction.Text = FormatCurrency(payroll.PayeDeduction);
        txtMembershipFee.Text = FormatCurrency(payroll.MembershipFee);
        txtTotalDeductions.Text = FormatCurrency(payroll.TotalDeductions);
        txtNetPay.Text = FormatCurrency(payroll.NetPay);
    }

    private bool TryGetPayrollInputs(out string contractorName, out decimal hoursWorked, out int dependents)
    {
        contractorName = txtContractorName.Text.Trim();
        hoursWorked = 0m;
        dependents = 0;

        if (string.IsNullOrWhiteSpace(contractorName))
        {
            ShowValidationMessage("Enter the contractor name.", txtContractorName);
            return false;
        }

        if (!TryParseDecimal(txtHoursWorked.Text, out hoursWorked) || hoursWorked < 0)
        {
            ShowValidationMessage("Enter a valid number of hours worked.", txtHoursWorked);
            return false;
        }

        if (!int.TryParse(txtDependents.Text.Trim(), out dependents) || dependents < 0 || dependents > MaxDependents)
        {
            ShowValidationMessage($"Enter a valid number of dependents between 0 and {MaxDependents}.", txtDependents);
            return false;
        }

        return true;
    }

    private static bool TryParseDecimal(string input, out decimal value)
    {
        var styles = NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign | NumberStyles.AllowThousands;

        return decimal.TryParse(input.Trim(), styles, CultureInfo.CurrentCulture, out value)
            || decimal.TryParse(input.Trim(), styles, CultureInfo.InvariantCulture, out value);
    }

    private void btnReset_Click(object sender, EventArgs e)
    {
        txtContractorName.Clear();
        txtHoursWorked.Clear();
        txtDependents.Clear();
        txtGrossPay.Clear();
        txtUifDeduction.Clear();
        txtPayeDeduction.Clear();
        txtMembershipFee.Clear();
        txtTotalDeductions.Clear();
        txtNetPay.Clear();
        txtContractorName.Focus();
    }

    private void btnExit_Click(object sender, EventArgs e)
    {
        Close();
    }

    private void ShowValidationMessage(string message, Control control)
    {
        MessageBox.Show(message, "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        control.Focus();
        if (control is TextBox textBox)
        {
            textBox.SelectAll();
        }
    }

    private static string FormatCurrency(decimal amount)
    {
        return amount.ToString("C2", SouthAfricaCulture);
    }
}
