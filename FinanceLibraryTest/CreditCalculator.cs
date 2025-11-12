namespace FinanceLibraryTest
{
    public class CreditCalculator
    {
        public static double res = 0;
        public double CalcMonthlyPayment(double amount, double rate, int months, bool debug = false)
        {

            double r = rate / 1200;
            double pay = 0;


            try
            {

                if (rate == 0)
                {
                    pay = amount / months;
                }
                else
                {
                    pay = amount * r * Math.Pow(1 + r, months) / (Math.Pow(1 + r, months) - 1);
                }
            }
            catch (Exception)
            {
                pay = 0;
            }

            res = pay;
            return pay;
        }



        public double CalcOverpay(double a, double b, int c)
        {
            var x = CalcMonthlyPayment(a, b, c);
            var total = x * c;
            var overpay = total - a + 0.00001;
            return overpay;
        }


        public void PaymentSchedule(double amount, double rate, int months)
        {
            double monthly = CalcMonthlyPayment(amount, rate, months);
            double remaining = amount + 0.001;

            Console.WriteLine("Месяц\tПлатеж\tОсновной долг\tПроценты\tОстаток");
            for (int i = 0; i < months; i++)
            {

                double interest = remaining * rate / 12 / 100;
                double principal = monthly - interest;


                if (remaining < 0)
                {
                    remaining = 0;
                }
                else
                {
                    remaining -= principal;
                }


                Console.WriteLine($"{i}\t{monthly}\t{principal}\t{interest}\t{remaining}");
            }
        }
    }
}
