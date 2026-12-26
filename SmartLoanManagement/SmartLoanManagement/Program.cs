using Microsoft.VisualBasic;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Text.RegularExpressions;

namespace SmartLoanManagement
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DateOnly applicationDate = new DateOnly(2027, 1, 15);

            string nationalID;
            Console.WriteLine("Enter NationalId");
            nationalID = Console.ReadLine();

            string fullName = "  mona ADEL hassan ";
            Console.WriteLine("Enter the fullName");
            fullName = Console.ReadLine();

            string email = "mona.adel@gmail.com";
            Console.WriteLine("Enter Emile");
            email = Console.ReadLine();

            DateOnly dateOfBirth;
            string dateOfBirthStr;
            Console.WriteLine("Enter the Date Of Birth in this foramte (yyyy/mm/dd)");
            dateOfBirthStr = Console.ReadLine();
            
            DateOnly employmentStartDate;
            string employmentStartDateStr;
            Console.WriteLine("Enter the Date Of Birth in this Employment Start Date  (yyyy/mm/dd)");
            employmentStartDateStr = Console.ReadLine();

            decimal monthlyNetIncome;
            string monthlyNetIncomeStr;
            Console.Write("Enter monthly Net Income:");
            monthlyNetIncomeStr = Console.ReadLine();

            decimal monthlyLivingExpense;
            string monthlyLivingExpenseStr;
            Console.WriteLine("Enter Monthly Living Expense:");
            monthlyLivingExpenseStr = Console.ReadLine();

            decimal existingMonthlyDebt = 1500;
            string existingMonthlyDebtStr;
            Console.WriteLine("Enter Existing Monthly Debt :");
            existingMonthlyDebtStr = Console.ReadLine();


            decimal requestAmount;
            string requestAmountStr;
            Console.WriteLine("Enter Reuest Amount : ");
            requestAmountStr = Console.ReadLine();


            int durationInMonth;
            string durationInMonthStr;
            Console.WriteLine("Enter Duration In Month:");
            durationInMonthStr = Console.ReadLine();


            decimal annualInterestRate;
            string annualInterestRateStr;
            Console.WriteLine("Enter Annual Interest Rate:");
            annualInterestRateStr = Console.ReadLine();
            //user enter the valid data
            //--------------------

            //National ID Validation
            DateOnly toDay = new DateOnly(DateTime.Today.Year, DateTime.Today.Month, DateTime.Today.Day);

            string NationalID = "28001150200458";

            Match match = Regex.Match(NationalID,
                @"^([1-9]{1})([0-9]{2})([0-9]{2})([0-9]{2})([0-9]{2})[0-9]{3}([0-9]{1})([0-9]{1})$");

            if (string.IsNullOrWhiteSpace(match.Value))
            {
                Console.WriteLine("Error: National identification number must contain exactly 14 digits.");
                return;
            }

            Console.WriteLine($"Paresed NationalId Number : {match.Value}");

            #region BirthDate
            //date of birth validation
            if (!DateOnly.TryParseExact(dateOfBirthStr,"dd/MM/yyyy", CultureInfo.InvariantCulture,DateTimeStyles.None, out dateOfBirth))
            {
                Console.WriteLine("Error: Invalid DateOfBith Formate.");
                return;
            }
            else if(dateOfBirth>toDay)
            {
                    Console.WriteLine("Error: Date of birth cannot be in the future.");
                    return;
            }
            Console.WriteLine($"Parsed dateOfBirth {dateOfBirth}");
            #endregion

            #region employmentStartDate 

            if (!DateOnly.TryParseExact(employmentStartDateStr, "dd/MM/yyyy", CultureInfo.InvariantCulture,DateTimeStyles.None, out employmentStartDate))
            {
                Console.WriteLine("Error: Invalid DateOfBirth Formate.");
                return;
            }
            else
            {
                if(employmentStartDate >= toDay)
                {
                    Console.WriteLine("Error: Employment start date cannot be in the future");
                    return;
                }

                if(employmentStartDate <= dateOfBirth)
                {
                    Console.WriteLine(" Error: Employment start date cannot be earlier than the date of birth.");
                    return;
                }
            }

             
            Console.WriteLine($"Parsed employmentStartDate {employmentStartDate}");

            #endregion

            #region Monthely Net Income
            if (!decimal.TryParse(monthlyNetIncomeStr, out monthlyNetIncome))
            {
                Console.WriteLine("Error: Invalid monthly Net Income Formate.");
                return;
            }
            else if(monthlyNetIncome<0)
            {
                    Console.WriteLine("Error: Monthly net income must be greater than zero.");
                    return;
            }
            Console.WriteLine($"Parsed monthlyNetIncome {monthlyNetIncome}");
            #endregion

            #region monthly Living Expense 
            
            if (!decimal.TryParse(monthlyLivingExpenseStr,out monthlyLivingExpense))
            {
                Console.WriteLine("Error: Invalid monthly Net Income Formate.");
                return;
            }
            else if(monthlyLivingExpense<0)
            {
                    Console.WriteLine("Error: Monthly net income must be greater than zero.");
                    return;
            }

            Console.WriteLine($"parsed monthly Living Expense: {monthlyLivingExpenseStr}");

            #endregion

            #region existing Monthly Debt

            if(!decimal.TryParse(existingMonthlyDebtStr,out existingMonthlyDebt))
            {
                Console.WriteLine("Error : Invalid Existing Monthly Debt Value");
                return;
            }
            if(existingMonthlyDebt < 0) 
            {
                Console.WriteLine("Error: Existing monthly debt payments cannot be negative.");
                return;
            }
            Console.WriteLine($"Parsed Existing Monthly Debt: {existingMonthlyDebt}");
            #endregion

            #region Request Amount             
            if(!decimal.TryParse(requestAmountStr,out requestAmount))
            {
                Console.WriteLine("Error : Invalid Request Amount Value");
            }
            if(requestAmount <= 0)
            {
                Console.WriteLine("Error: Requested financing amount must be greater than zero.");
                return ;
            }
            Console.WriteLine($"Parsed Request Amount Value {requestAmount}");
            #endregion
           
            #region Financing Duration
 
            if(!int.TryParse(durationInMonthStr, out durationInMonth))
            {
                Console.WriteLine("Error : Invalid Duration In Month Value");
            }
            if(durationInMonth <= 0)
            {
                Console.WriteLine("Error: Requested financing Duration must be greater than zero.");
                return ;
            }
            Console.WriteLine($"Parsed Financing Duration Value {durationInMonth}");
            #endregion

            #region annual Interest Rate;
 
            if (!decimal.TryParse(annualInterestRateStr,out annualInterestRate))
            {
                Console.WriteLine("Error Inavlid Annual interest rate.");
                return;
            }
            if(annualInterestRate < 0)
            {
                Console.WriteLine("Error: Annual interest rate cannot be negative.");
                return;
            }
            Console.WriteLine($"Parsed Annual Interest Rate {annualInterestRate}");
            #endregion

            #region story2.2
            /*****************************/

            /*
            *            FINANCIAL POSITION
            *            Monthly Net Income                    : 25,000.00 EGP
            *            Monthly Living Expenses               : 8,000.00 EGP
            *            Existing Monthly Debt Payments        : 1,500.00 EGP
            *            Disposable Income Before Financing    : 15,500.00 EGP
            *            Current Debt-to-Income Ratio          : 6.00%
            *           Total Monthly Debt After Financing    : 6,492.41 EGP
            *            Updated Debt-to-Income Ratio          : 25.97%
            *            Remaining Monthly Income              : 10,507.59 EGP 
            */

            decimal DdisposableIncomeBeforeFinancing = monthlyNetIncome - monthlyLivingExpense - existingMonthlyDebt;
            decimal currentDebtToIncomeRatio = (existingMonthlyDebt / monthlyNetIncome)*100;

            decimal totalMonthlyDebtAfterFinancing;//installment
            decimal totalDepetToIncomeRatio;
            decimal remainingMonthlyIncome;

            /*****************************/
            #endregion

            #region story 2.3
            //flate plan
            decimal totalInterest = annualInterestRate / 100 * requestAmount;
            decimal flateMonthelyInstallment = (requestAmount + totalInterest ) / durationInMonth;
            decimal flatTotalRepayment = requestAmount + totalInterest;

            //reducing plan 
            decimal reducingMonthelyInstallment = 0;
            decimal reducingTotalInterest   = 0m; //story 2.5
            decimal reducingTotalRepayment  = 0m;
            DateOnly[] reducingPlanDates = new DateOnly[durationInMonth];
            decimal[,] reducingPlan = new decimal[durationInMonth, 4];
            
            decimal monthelyRate = (annualInterestRate / 12) / 100;

            if (annualInterestRate != 0)
            {

                decimal temp = Convert.ToDecimal(Math.Pow((double)(monthelyRate + 1), (double)durationInMonth));

                reducingMonthelyInstallment = Math.Round((requestAmount * monthelyRate * temp) / (temp - 1), 2);

                reducingTotalRepayment = durationInMonth * reducingMonthelyInstallment;

                //so now it's the time to calculate the total interest 
                //we are going to use a 2D array 
                // openingBalance ,interest , closingBalcane = openingBalance - installemnt(rounded to 2 positions) 
                //reducing total interesst = sum of generated interset in each iteraion 
                //reducing total repayment = sum of generated installemnt in each iteraion 
            }
            else
            {
                reducingMonthelyInstallment = flateMonthelyInstallment;
                reducingTotalRepayment = flatTotalRepayment;
            }

                
                
            decimal openingBalance = requestAmount;

            for(int i = 0;i<durationInMonth;i++)
            {

                //oepning balcance//
                reducingPlan[i,0] = openingBalance;

                /********************/
                //interest
                decimal tempInterest = Math.Round(openingBalance * monthelyRate,2);
                reducingTotalInterest += tempInterest;
                reducingPlan[i,1] = tempInterest;
                /********************/

                //principle
                reducingPlan[i,2] = reducingMonthelyInstallment - tempInterest;

                //next opening balance 
                openingBalance = Math.Round(openingBalance - reducingPlan[i, 2], 2);

                reducingPlan[i, 3] = openingBalance;


            }

            //we need to calulate the data also 

            DateOnly nextDate = applicationDate; 

            for(int i = 0; i < durationInMonth; i++)
            {
                nextDate = nextDate.AddMonths(1);

                //if the day number of the next data changed because the day dose not exist in the month
                if (nextDate.Day != applicationDate.Day && DateTime.DaysInMonth(nextDate.Year,nextDate.Month+1) >= applicationDate.Day)
                    nextDate = nextDate.AddDays(applicationDate.Day-nextDate.Day);

                reducingPlanDates[i] = nextDate;
            }


            #endregion

            //Total monthly debt after financing:
            totalMonthlyDebtAfterFinancing = existingMonthlyDebt + reducingMonthelyInstallment;
            //Updated debt-to - income ratio:
            totalDepetToIncomeRatio = Math.Round(((totalMonthlyDebtAfterFinancing/monthlyNetIncome) * 100),2);
            //Remaining monthly income
            remainingMonthlyIncome = monthlyNetIncome - monthlyLivingExpense - totalMonthlyDebtAfterFinancing;
            #region story 2.4

            //calc the age 
            int age = DateTime.Now.Year-dateOfBirth.Year;


            /*EMPLOYEMENT MONTHS CALCULATION*/

            int numberOfYears = DateTime.Now.Year - employmentStartDate.Year;
            int numberOfMonths = DateTime.Now.Month - employmentStartDate.Month;

            if (DateTime.Now.Month < employmentStartDate.Month)
                if (numberOfYears != 0)
                {
                    numberOfYears--;
                    numberOfMonths += 12;
                }
                 
            if (employmentStartDate.Day > DateTime.Now.Day)
                numberOfMonths--;



            int employementMonthes = numberOfYears*12+numberOfMonths;


            bool isAgeElligbale = age >= 21 && age <= 60;

            bool isMonthelyNetIncomeElligable = monthlyNetIncome >= 5000;

            bool isEmployementDurationElligable = employementMonthes >= 6;

            bool isFinancingDurationElligable = durationInMonth >= 6 && durationInMonth <= 60;

            bool isRequestedFinancingAmountElligable = requestAmount <= 500_000;

            bool isTotalDepetToIncomeRationElligable = totalDepetToIncomeRatio <= 40;

            bool isRemainingMonthlyIncomeelligbale = remainingMonthlyIncome >= 2000;

            bool applicationDecision = isAgeElligbale &&
                                       isMonthelyNetIncomeElligable &&
                                       isEmployementDurationElligable &&
                                       isFinancingDurationElligable &&
                                       isRequestedFinancingAmountElligable &&
                                       isTotalDepetToIncomeRationElligable &&
                                       isRemainingMonthlyIncomeelligbale;
            string riskLevel;
            if (totalDepetToIncomeRatio <= 20)
                riskLevel = "Low Risk";
            else if (totalDepetToIncomeRatio <= 30)
                riskLevel = "Medium Risk";
            else if (totalDepetToIncomeRatio <= 40)
                riskLevel = "High Risk";
            else
                riskLevel = "Unacceptable Risk";




            // customer reference 
            // 01234567
            string customerReference = $"LN-{applicationDate.Year}{applicationDate.Month}{applicationDate.Day}-{NationalID.Substring(NationalID.Length-4)}";

            Console.WriteLine("=========================================================================================================================");
            Console.WriteLine("                                    SMART LOAN MANAGEMENT SYSTEM - FINANCING REPORT");
            Console.WriteLine("=========================================================================================================================");
            Console.WriteLine($"Customer Reference                             : {customerReference}");
            Console.WriteLine($"Application Date                               : {applicationDate:dd/MM/yyyy}");
            Console.WriteLine("-------------------------------------------------------------------------------------------------------------------------");
            Console.WriteLine("CUSTOMER PROFILE");
            Console.WriteLine($"Full Name                                       : {fullName}");
            Console.WriteLine($"Full Name                                       : {NationalID}");
            Console.WriteLine($"Email Provider                                  : {email.Split("@")[1]}");
            Console.WriteLine($"Date of Birth                                   : {dateOfBirth}");
            Console.WriteLine($"Age                                             : {age}");
            Console.WriteLine($"Employement Start Date                          : {employementMonthes} monthes");
            Console.WriteLine("-------------------------------------------------------------------------------------------------------------------------");
            Console.WriteLine("REQUESTED FINANCING");
            Console.WriteLine($"Financing Amount                                 : {requestAmount}");
            Console.WriteLine($"Financing Duration                               : {durationInMonth}");
            Console.WriteLine($"Annual Interest Rate                             : {annualInterestRate}%");
            Console.WriteLine("-------------------------------------------------------------------------------------------------------------------------");
            Console.WriteLine("FINANCIAL POSITION");
            Console.WriteLine($"Monthly Net Income                               : {monthlyNetIncomeStr}");
            Console.WriteLine($"Monthly Living Expenses                          : {monthlyLivingExpenseStr}");
            Console.WriteLine($"Existing Monthly Debt Payments                   : {existingMonthlyDebt}");
            Console.WriteLine($"Disposable Income Before Financing               : {DdisposableIncomeBeforeFinancing}");
            Console.WriteLine($"Current Debt-to-Income Ratio                     : {currentDebtToIncomeRatio}%");
            Console.WriteLine($"Total Monthly Debt After Financing               : {totalMonthlyDebtAfterFinancing}");
            Console.WriteLine($"Updated Debt-to-Income Ratio                     : {totalDepetToIncomeRatio}");
            Console.WriteLine($"Remaining Monthly Income                         : {remainingMonthlyIncome}");
            Console.WriteLine("-------------------------------------------------------------------------------------------------------------------------");
            Console.WriteLine("RISK AND ELIGIBILITY");
            Console.WriteLine($"Risk Classification                              : {riskLevel}");
            Console.WriteLine($"Application Decision                             : {applicationDecision}");
            Console.WriteLine($"First Payment Date                               : {reducingPlanDates[0]}");
            Console.WriteLine($"Final Payment Date                               : {reducingPlanDates[durationInMonth-1]}");
            Console.WriteLine("-------------------------------------------------------------------------------------------------------------------------");
            Console.WriteLine("MONTHLY REPAYMENT SCHEDULE (REDUCING BALANCE, EGP)");
            Console.WriteLine("No.  Due Date      Opening Balance      Payment     Interest     Principal   Closing Balance");

            for(int i= 0; i < durationInMonth; i++)
            {
                 //openingBalance ,interest , closingBalcane = openingBalance - installemnt(rounded to 2 positions)
                Console.WriteLine($"{i}\t\t{reducingPlanDates[i]}\t\t{reducingPlan[i,0]}\t\t{reducingMonthelyInstallment}\t\t{reducingPlan[i,1]}\t\t{reducingMonthelyInstallment-reducingPlan[i,1]}\t\t{reducingPlan[i,3]}");
            }

            Console.WriteLine("=========================================================================================================================");

            #endregion

        }
    }
}
