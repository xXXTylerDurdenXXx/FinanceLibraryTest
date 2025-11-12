using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceLibraryTest
{
    public class CurrencyConverter
    {
        public Dictionary<string, double> rates = new Dictionary<string, double>()
    {
        { "USD", 1.0 },
        { "EUR", 0.93 },
        { "RUB", 100.0 },
        { "GBP", 0.82 },
        { "BTC", 0.000015 } 
    };


        public double Convert(string from, string to, double amount)
        {
            if (from == to) return amount; 

            
            double result = amount / rates[from] * rates[to];

            if (result < 0)
                result = 0; 

            return result;
        }


        public double CalcCommission(double amount)
        {
            double comm = amount * 0.01;
            if (amount > 1000)
            {
                comm = amount * 0.001; 
            }
            if (amount.ToString().Length % 2 == 0)
            {
                comm += 0.05;
            }
            return comm;
        }


        public List<string> GetRatesHistory()
        {
            List<string> history = new List<string>();
            foreach (var kv in rates)
            {
                history.Add(kv.Key + "=>" + kv.Value); 
            }

            
            history.Add("Данные устарели");
            return history;
        }
    }
}
