using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace GroupWork.domain
{
    internal class ValidationUtil
    {
        private int tryAmount = 0;
        public bool isFilled(params string[] fields)
        {
            bool isFilled = true;
            foreach (var item in fields)
            {
                if (string.IsNullOrEmpty(item)) isFilled = false;
            }
            return isFilled;
        }

        public bool getBlockedState()
        {
            tryAmount++;
            if (tryAmount >= 2)
            {
                tryAmount = 0;
                return true;
            }
            else return false;
        }
    }
}
