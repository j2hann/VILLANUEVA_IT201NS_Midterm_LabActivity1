using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VILLANUEVA_IT201NS_Lesson5Activity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void groupBox6_Enter(object sender, EventArgs e)
        {

        }

        private double GetDouble(TextBox textBox)
        {
            if (double.TryParse(textBox.Text, out double result))
            {
                return result;
            }
            return 0;
        }
        private void btnGrossIncome_Click(object sender, EventArgs e)
        {
            double basicIncome = GetDouble(txtBasicRate) * GetDouble(txtBasicHours);
            txtBasicIncome.Text = basicIncome.ToString("F2");

            double honorariumIncome = GetDouble(txtHonorariumRate) * GetDouble(txtHonorariumHours);
            txtHonorariumIncome.Text = honorariumIncome.ToString("F2");

            double otherIncome = GetDouble(txtOtherRate) * GetDouble(txtOtherHours);
            txtOtherIncome.Text = otherIncome.ToString("F2");

            double grossIncome = basicIncome + honorariumIncome + otherIncome;
            txtGrossIncome.Text = grossIncome.ToString("F2");

            txtPagibig.Text = "200.00";

            double sss = CalculateSSS(grossIncome);
            txtSSS.Text = sss.ToString("F2");

            double philHealth = CalculatePhilHealth(basicIncome);
            txtPhilHealth.Text = philHealth.ToString("F2");

            double taxableIncome = grossIncome - (sss + philHealth + 200);
            double incomeTax = CalculateIncomeTax(taxableIncome);
            txtIncomeTax.Text = incomeTax.ToString("F2");
        }

        private void btnNetIncome_Click(object sender, EventArgs e)
        {
            double totalDeductions =
                GetDouble(txtSSS) +
                GetDouble(txtPhilHealth) +
                GetDouble(txtPagibig) +
                GetDouble(txtIncomeTax) +
                GetDouble(txtSSSLoan) +
                GetDouble(txtPagibigLoan) +
                GetDouble(txtFacultyDeposit) +
                GetDouble(txtFacultyLoan) +
                GetDouble(txtSalaryLoan) +
                GetDouble(txtOtherLoans);

            txtTotalDeductions.Text = totalDeductions.ToString("F2");

            double grossIncome = GetDouble(txtGrossIncome);
            double netIncome = grossIncome - totalDeductions;

            txtNetIncome.Text = netIncome.ToString("F2");
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            txtEmployeeNumber.Clear();
            txtFirstName.Clear();
            txtMiddleName.Clear();
            txtSurname.Clear();
            txtDepartment.Clear();
            txtPaydate.Clear();

            txtBasicRate.Clear();
            txtBasicHours.Clear();
            txtBasicIncome.Clear();

            txtHonorariumRate.Clear();
            txtHonorariumHours.Clear();
            txtHonorariumIncome.Clear();

            txtOtherRate.Clear();
            txtOtherHours.Clear();
            txtOtherIncome.Clear();

            txtGrossIncome.Clear();
            txtNetIncome.Clear();
            txtTotalDeductions.Clear();

            txtSSS.Clear();
            txtPhilHealth.Clear();
            txtPagibig.Clear();
            txtIncomeTax.Clear();

            txtSSSLoan.Clear();
            txtPagibigLoan.Clear();
            txtFacultyDeposit.Clear();
            txtFacultyLoan.Clear();
            txtSalaryLoan.Clear();
            txtOtherLoans.Clear();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Ready to update records.", "Update", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private double CalculateSSS(double grossIncomePerCutOff)
        {
            double monthlyComp = grossIncomePerCutOff * 2;
            double msc = 0;

            if (monthlyComp < 5250)
            {
                msc = 5000.0;
            }
            else if (monthlyComp >= 34750)
            {
                msc = 35000;
            }
            else
            {
                int step = (int)Math.Floor((monthlyComp - 5250) / 500);
                msc = 5500 + (step * 500);
            }

            double monthlyEmployeeContribution = msc * 0.05;

            return monthlyEmployeeContribution / 2;
        }

        private double CalculatePhilHealth(double basicIncomePerCutOff)
        {
            double monthlyBasic = basicIncomePerCutOff * 2;
            double monthlyPremium = 0;

            if (monthlyBasic <= 10000)
            {
                monthlyPremium = 500;
            }
            else if (monthlyBasic >= 100000)
            {
                monthlyPremium = 5000;
            }
            else
            {
                monthlyPremium = monthlyBasic * 0.05;
            }

            double employeeMonthlyShare = monthlyPremium / 2;
            return employeeMonthlyShare / 2;
        }

        private double CalculateIncomeTax(double taxableIncomePerCutOff)
        {
            double annualTaxable = taxableIncomePerCutOff * 24;
            double annualTax = 0;

            if (annualTaxable <= 250000)
            {
                annualTax = 0.0;
            }
            else if (annualTaxable <= 400000)
            {
                annualTax = (annualTaxable - 250000) * 0.15;
            }
            else if (annualTaxable <= 800000)
            {
                annualTax = 22500 + ((annualTaxable - 400000) * 0.20);
            }
            else if (annualTaxable <= 2000000.0)
            {
                annualTax = 102500 + ((annualTaxable - 800000) * 0.25);
            }
            else if (annualTaxable <= 8000000.0)
            {
                annualTax = 402500 + ((annualTaxable - 2000000) * 0.30);
            }
            else
            {
                annualTax = 2202500 + ((annualTaxable - 8000000) * 0.35);
            }

            return annualTax / 24;
        }
    }
}
