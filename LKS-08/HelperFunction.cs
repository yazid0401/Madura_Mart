using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LKS_08
{
    public static class HelperFunction
    { 
        public static string EncryptSHA256(string plaintext)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(plaintext);
                byte[] hash = sha256.ComputeHash(bytes);
                return BitConverter.ToString(hash).Replace("-", "").ToLower();
            }
        }

        public static bool VerifySHA256 (string plaintext, string hash)
        {
            string newhash = EncryptSHA256(plaintext);
            return newhash.Equals(hash, StringComparison.OrdinalIgnoreCase);
        }

        public static bool CheckBlank(Control ctrl)
        {
            foreach (TextBox c in ctrl.Controls.OfType<TextBox>())
            {
                if (c.Text == string.Empty)
                {
                    return false;
                }
            }
            return true;
        }

        public static void ClearData (Control ctrl)
        {
            foreach (TextBox c in ctrl.Controls.OfType<TextBox>())
            {
                c.Text = string.Empty;
            }
            foreach (NumericUpDown c in ctrl.Controls.OfType<NumericUpDown>())
            {
                c.Value = c.Minimum;
            }
            foreach (PictureBox c in ctrl.Controls.OfType<PictureBox>())
            {
                c.Image = null;
            }
            foreach (RadioButton c in ctrl.Controls.OfType<RadioButton>())
            {
                c.Checked = false;
            }
        }
    }
}
