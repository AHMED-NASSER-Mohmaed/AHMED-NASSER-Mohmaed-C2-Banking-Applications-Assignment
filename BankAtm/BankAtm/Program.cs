using System.Net.Http.Headers;

namespace BankAtm
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int userPIN = 1234; 
            int attempsCount = 3;
            bool isUserLoogedIn = false;

            while(attempsCount!=0)
            {
                Console.WriteLine("Enter PIN: ");
                string? inputPIN = Console.ReadLine();

                bool isInputValidNumber = int.TryParse(inputPIN, out int result);

                if (isInputValidNumber && result == userPIN)
                {
                    isUserLoogedIn=true;
                    break;
                }
                Console.WriteLine($"You have only {--attempsCount} attemps\n");
            }
            if (!isUserLoogedIn) {
                Console.WriteLine("sotry you have been consumed all the attemps for entering your PIN code.");
                return;
            } 

            Console.WriteLine("Welcom in your account");

            int initialCustomerBalance = 15000;
            int totalWithDrawAmout = 0;
            int totalDepositeAmount = 0;
            //int finalBalance (calculated) = InitilacustomerBalance + TotalDepositeAmount - TotalWithDrawAmout;
            //if InitilacustomerBalance < FinalBalance then increase else Decresed

            //-----------------
            int machineTowHunderNotesNumber = 20;
            int machineOneHunderNotesNumber = 30;



            const int MAX_WITHDRAW_PER_DAY = 10_000;
            const int MAX_WITHDRAW_Per_TRANSACTION = 5000;
            const int MAX_Deposite_Per_TRANSACTION = 20_000;

            string[] menue = ["check Balance", "WithDraw Cash", "Deposit Cash", "Exist"];

            //atthe beginig the user dosenot have any choice
            int selectedChoice;

            do
            {
                //at the begining we have to display the menu 
                for (int i = 0; i < menue.Length; i++)
                {
                    Console.Write($"{i + 1}. {menue[i]}\t\t");
                }
                Console.Write("\nchoose : ");

                //get menue selected item from user 
                if (!int.TryParse(Console.ReadLine(), out int userInput))
                {
                    Console.WriteLine("Wrong choice try again.");
                } else
                {
                    if (userInput == 1) // user needs to check balance
                        Console.WriteLine($"your current balance is: {initialCustomerBalance + totalDepositeAmount - totalWithDrawAmout}");
                    else if (userInput == 2) // user needs to withdraw an amount
                    {
                        Console.Write("Amount to Withdraw:");
                        if (!int.TryParse(Console.ReadLine(), out int inputWithDrawAmout))
                            Console.WriteLine($"Invalid Required Amount");
                        else if (inputWithDrawAmout < 100)
                            Console.WriteLine("you can not withdraw an amount smaller than 100 pound");
                        else if (inputWithDrawAmout % 100 != 0) //The amount must be a multiple of 100
                            Console.WriteLine("you can not with draw a note of type 50 pound. the avilable only of type 200 and 100 pound");
                        else if (inputWithDrawAmout > MAX_WITHDRAW_Per_TRANSACTION)
                            Console.WriteLine($"you can not withdraw an amount greater than {MAX_WITHDRAW_Per_TRANSACTION} pound");
                        else if (inputWithDrawAmout + totalWithDrawAmout > MAX_WITHDRAW_PER_DAY) // not more than the dialy limit
                            Console.WriteLine("you have exceed the dialy limit");
                        else if (inputWithDrawAmout > initialCustomerBalance)
                            Console.WriteLine("sorry.the required amount is not available.");
                        else
                        {
                            //the user now can with draw the amount 
                            int twoHunderNotesNumber = inputWithDrawAmout / 200;
                            int oneHunderedNotesNumber = (inputWithDrawAmout - twoHunderNotesNumber * 200) / 100;

                            if (twoHunderNotesNumber > machineTowHunderNotesNumber)
                            {
                                oneHunderedNotesNumber += (twoHunderNotesNumber - machineTowHunderNotesNumber) * 2;
                                twoHunderNotesNumber = machineTowHunderNotesNumber;
                            }
                            if (oneHunderedNotesNumber > machineOneHunderNotesNumber)
                                Console.WriteLine("sorry the required amount dose not avilable");
                            else
                            {
                                machineTowHunderNotesNumber -= twoHunderNotesNumber;
                                machineOneHunderNotesNumber -= oneHunderedNotesNumber;
                                totalWithDrawAmout += inputWithDrawAmout;
                                Console.WriteLine($"{inputWithDrawAmout} is {twoHunderNotesNumber} 200s and {oneHunderedNotesNumber} 100s");
                            }
                        }

                    }//end of withdraw amount 
                    else if (userInput == 3)
                    {
                        //accept from user how many bancknotes that he wants the enter it 
                        Console.WriteLine("enter the number of bancknotes that you want to deposite it:");

                        if (!int.TryParse(Console.ReadLine(), out int inputNumOfBanknotes))
                            Console.WriteLine("not a valid number");
                        else
                        {
                            //accept the banknotes from user one by one
                            int totalSum = 0;
                            int nextBanknote;
                            int numberOfTwoHunderedBanknotes = 0;
                            int numberOfOneHunderedBanknotes = 0;

                            for(int i =0; i < inputNumOfBanknotes; ++i)
                            {
                                Console.Write("\nenter the next banknote:");
                                if (!int.TryParse(Console.ReadLine(), out nextBanknote))
                                    Console.WriteLine("invalid Banknote value.");
                                else if(!(nextBanknote == 100 || nextBanknote == 200))
                                    Console.WriteLine("invalid Banknote value. \t Accept only 100 and 200 EGP.");
                                else if (nextBanknote + totalSum > MAX_Deposite_Per_TRANSACTION)
                                {
                                    Console.WriteLine("sorry.you are going to exceed the max Deposite Amount for you per day.");
                                    break;
                                }
                                else
                                {
                                    totalSum += nextBanknote;

                                    if (nextBanknote == 200)
                                        numberOfTwoHunderedBanknotes += 1;
                                    else
                                        numberOfOneHunderedBanknotes++;
                                }
                            }

                            if (totalSum>0)
                            {
                                Console.WriteLine($"the accepted Deposite Amount is : {totalSum}");
                                totalDepositeAmount += totalSum;
                                machineOneHunderNotesNumber += numberOfOneHunderedBanknotes;
                                machineTowHunderNotesNumber += numberOfTwoHunderedBanknotes;
                            }
                            else
                                Console.WriteLine("no deposit was made.");

                        }
                    }

                }

                selectedChoice = userInput;

            } while (selectedChoice != 4);

            Console.WriteLine("====== Session Summary ======");
            Console.WriteLine($"Opening balance  : {initialCustomerBalance}");
            Console.WriteLine($"Total Withdraw   : {totalWithDrawAmout}");
            Console.WriteLine($"Total Deposite   : {totalDepositeAmount}");
            Console.WriteLine($"final Balance    : {initialCustomerBalance+totalDepositeAmount-totalWithDrawAmout}");
            string balanceStatus =  totalDepositeAmount < totalWithDrawAmout ? "Decreased" : "Increased";
            Console.WriteLine($"Balance Status   : {balanceStatus}");
            


        }
    }
}
