using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        private List<string> wordsList = new List<string>();
        public Form1()
        {
            InitializeComponent();
            DemoFill();
        }

        private void DemoFill()
        {
            wordsList.Add("5,5");
            wordsList.Add("банан");
            wordsList.Add("5,5");
            wordsList.Add("апельсин");
            lstOriginal.Items.Clear();
            foreach (string word in wordsList)
            {
                lstOriginal.Items.Add(word);
            }
        }
        ErrorProvider errorProvider = new ErrorProvider();
        /// <summary>
        /// Функция для замены
        /// </summary>
        private List<T> ReplaceElements<T>(List<T> sourceList, T oldValue, T newValue)
        {
            List<T> resultList = new List<T>();
            foreach (T item in sourceList)
            {
                if (item.Equals(oldValue))
                {
                    resultList.Add(newValue);
                }
                else
                {
                    resultList.Add(item);
                }
            }
            return resultList;
        }
        private void btnReplace_Click(object sender, EventArgs e)
        {
            errorProvider.Clear();
            string oldVal = txtOldValue.Text.Trim();
            string newVal = txtNewValue.Text.Trim();
            if (String.IsNullOrEmpty(oldVal))
            {
                errorProvider.SetError(txtOldValue, "Заполните поле, которое хотите заменить!");
                return;
            }
            if (String.IsNullOrEmpty(newVal)) 
            {
                errorProvider.SetError(txtNewValue, "Заполните поле, на которое хотите заменить!");
                return;
            }
            List<string> replacedList = ReplaceElements<string>(wordsList, oldVal, newVal);
            lstResult.Items.Clear();
            foreach (string word in replacedList)
            {
                lstResult.Items.Add(word);
            }
        }
    }
}
