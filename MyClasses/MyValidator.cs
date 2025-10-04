using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SpaceToDoList
{
    public class MyValidator
    {
        public static bool ValidateTextBoxWhiteSpace(TextBox txt, ErrorProvider ep, string ErrorMessage)
        {
            if (string.IsNullOrWhiteSpace(txt.Text))
            {
                ep.SetError(txt, ErrorMessage);

                return false;
            }

            else
            {
                ep.SetError(txt, "");

                return true;
            }
        }

        public static bool ValidateTextBoxOnlyNumbers(TextBox txt, ErrorProvider ep, string ErrorMessage)
        {
            if (string.IsNullOrWhiteSpace(txt.Text) || !int.TryParse(txt.Text, out int value) || value <= 0)
            {
                ep.SetError(txt, ErrorMessage);

                return false;
            }

            else
            {
                ep.SetError(txt, "");

                return true;
            }
        }

        public static bool ValidateMaskedTextBox(MaskedTextBox msktxt, ErrorProvider ep, string ErrorMessage)
        {
            if (!msktxt.MaskFull)
            {
                ep.SetError(msktxt, ErrorMessage);

                return false;
            }

            else
            {
                ep.SetError(msktxt, "");

                return true;
            }
        }

        public static bool ValidateComboBox(ComboBox cmb, ErrorProvider ep, string ErrorMessage)
        {
            if (string.IsNullOrWhiteSpace(cmb.Text) || cmb.SelectedIndex == -1)
            {
                ep.SetError(cmb, ErrorMessage);

                return false;
            }

            else
            {
                ep.SetError(cmb, "");

                return true;
            }
        }
    }
}
