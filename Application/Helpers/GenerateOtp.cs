using OtpNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Helpers
{
    public static class GenerateOtp
    {
        public static string generateForResetPassword(string individualkey)
        {
            var key = Base32Encoding.ToBytes(individualkey);
            var totp = new Totp(key, step: 300, totpSize: 6);
            string otp = totp.ComputeTotp();
            return otp;
        }
        public static bool ValidateForResetPassword(string individualkey, string inputOtp)
        {
            var key = Base32Encoding.ToBytes(individualkey);
            var totp = new Totp(key, step: 300, totpSize: 6);
            string otp = totp.ComputeTotp();

            bool isValid = totp.VerifyTotp(inputOtp, out long timeStepMatched, VerificationWindow.RfcSpecifiedNetworkDelay);
            return (isValid == true)? true: false;
        }

    }
}
