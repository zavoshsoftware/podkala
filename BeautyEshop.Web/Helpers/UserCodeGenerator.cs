using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BeautyEshop.Web.Helpers
{
    public static class UserCodeGenerator
    {
        public static string GenerateUniqueCode(HashSet<string> existingCodes)
        {
            Random random = new Random();
            string code;
            do
            {
                code = GenerateRandomCode(random);
            } while (existingCodes.Contains(code)); // اگر کد تکراری بود دوباره تولید می‌کند

         //   existingCodes.Add(code); // اضافه کردن کد جدید به لیست کدهای موجود
            return code;
        }

        // متدی برای تولید یک رشته 8 رقمی تصادفی
        static string GenerateRandomCode(Random random)
        {
            char[] chars = new char[6];
            for (int i = 0; i < 6; i++)
            {
                chars[i] = (char)('0' + random.Next(0, 10)); // تولید یک رقم تصادفی بین 0 تا 9
            }
            return new string(chars);
        }

        
    }
}