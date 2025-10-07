//Code von Robert-Stefan Csipai
//ein bisschen durcheinander
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace CaesarCodeGUI
{
    public partial class Form1 : Form
    {
        //For FreiMaurer
        PictureBox[] pictureBox = new PictureBox[300];
        Label[] label = new Label[300];
        string pigpenDecText = "";

        //Methods Caesar/Vigenere

        //For saving files
        public static void SaveData(string contentToSave)
        {
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
                saveFileDialog.Title = "Save Text File";
                saveFileDialog.DefaultExt = "txt";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string fileName = saveFileDialog.FileName;

                    try
                    {

                        File.WriteAllText(fileName, contentToSave);
                        MessageBox.Show("Datei erfolgreich gespeichert!");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Fehler beim Speichern der Datei: {ex.Message}");
                    }
                }
            }

        }

        //For loading files
        public static string LoadData()
        {
            string fileContent = "";
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
                openFileDialog.Title = "Open Text File";


                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {

                    string fileName = openFileDialog.FileName;

                    try
                    {

                        fileContent = File.ReadAllText(fileName);



                        MessageBox.Show("Datei erfolgreich geladen!");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Fehler beim Laden der Datei: {ex.Message}");
                    }
                }
            }
            return fileContent;
        }

        //Repeat the keyword the amount of times needed
        static String generateKey(String str, String key)
        {
            int x = str.Length;

            for (int i = 0; ; i++)
            {
                if (x == i)
                    i = 0;
                if (key.Length == str.Length)
                    break;
                key += (key[i]);
            }
            return key;
        }

        //Form Code

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        //Verschlüsseln Caesar
        private void button1_Click(object sender, EventArgs e)
        {
            string textFromShift = textBox3.Text;
            char offset;
            if (int.TryParse(textFromShift, out _) == true)
            {
                string textFromMessage1 = textBox2.Text;
                int shift = Int32.Parse(textFromShift);
                char[] result = new char[textFromMessage1.Length];
                for (int i = 0; i < textFromMessage1.Length; i++)
                {
                    if (char.IsLetter(textFromMessage1[i]))
                    {
                        if (char.IsUpper(textFromMessage1[i]))
                            offset = 'A';
                        else
                            offset = 'a';

                        result[i] = (char)((textFromMessage1[i] + shift - offset + 26) % 26 + offset);
                    }
                    else
                    {
                        result[i] = textFromMessage1[i];
                    }
                }
                string donetext = new string(result);
                textBox5.Text = donetext;
                MessageBox.Show("Text erfolgreich verschlüsselt!");
            }
            else
            {
                MessageBox.Show("Bitte geben Sie eine Zahl beim Verschiebung ein!");
            }


        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Programm beenden?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        //Entschlüsseln Caesar
        private void Entschlüsseln_Click(object sender, EventArgs e)
        {
            string textFromShift = textBox3.Text;
            char offset;
            if (int.TryParse(textFromShift, out _) == true)
            {
                string textFromMessage1 = textBox5.Text;
                int shift = Int32.Parse(textFromShift);
                char[] result = new char[textFromMessage1.Length];
                for (int i = 0; i < textFromMessage1.Length; i++)
                {
                    if (char.IsLetter(textFromMessage1[i]))
                    {
                        if (char.IsUpper(textFromMessage1[i]))
                            offset = 'A';
                        else
                            offset = 'a';

                        result[i] = (char)((textFromMessage1[i] - shift - offset + 26) % 26 + offset);
                    }
                    else
                    {
                        result[i] = textFromMessage1[i];
                    }
                }
                string donetext = new string(result);
                textBox2.Text = donetext;

                MessageBox.Show("Text erfolgreich entschlüsselt!");
            }
            else
            {
                MessageBox.Show("Bitte geben Sie eine Zahl ein!");
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged_1(object sender, EventArgs e)
        {
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox2.Text = LoadData();
        }

        private void txtspeichern1_Click(object sender, EventArgs e)
        {
            string contentToSave = textBox2.Text;
            SaveData(contentToSave);

        }

        private void button5_Click(object sender, EventArgs e)
        {
            string contentToSave = textBox5.Text;
            SaveData(contentToSave);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox5.Text = LoadData();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void checkbtn_Click(object sender, EventArgs e)
        {
            char[] Alphabet = { 'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J', 'K', 'L', 'M', 'N', 'O', 'P', 'Q', 'R', 'S', 'T', 'U', 'V', 'W', 'X', 'Y', 'Z', };
            string textFromShift = textBox3.Text;

            if (int.TryParse(textFromShift, out _) == true)
            {
                int shift = Convert.ToInt32(textFromShift);
                for (int i = 0; i < Alphabet.Length; i++)
                {
                    dataGridView1.Rows[0].Cells[i].Value = (char)(Alphabet[(i + shift + 26) % 26]);
                }
            }

            else
            {
                MessageBox.Show("Bitte geben Sie nur Ziffern beim Verschiebung ein!");
            }

        }

        private void loadEncVig_Click(object sender, EventArgs e)
        {
            decPlainTextVig.Text = LoadData();
        }



        private void saveEncVig_Click(object sender, EventArgs e)
        {
            string contentToSave = decPlainTextVig.Text;
            SaveData(contentToSave);
        }

        private void decPlainTextVig_TextChanged(object sender, EventArgs e)
        {

        }

        private void encPlainTextVig_TextChanged(object sender, EventArgs e)
        {

        }

        private void loadDecVig_Click(object sender, EventArgs e)
        {
            encPlainTextVig.Text = LoadData();
        }

        private void saveDecVig_Click(object sender, EventArgs e)
        {
            string contentToSave = decPlainTextVig.Text;
            SaveData(contentToSave);
        }

        //Vigenere Encrypt
        private void encryptVig_Click(object sender, EventArgs e)
        {
            string[] alphabet = { "a", "b", "c", "d", "e", "f", "g", "h", "i", "j", "k", "l", "m", "n", "o", "p", "q", "r", "s", "t", "u", "v", "w", "x", "y", "z" };
            string encryptedMessage = "";
            string message = decPlainTextVig.Text;
            string key = keywordVig.Text.ToLower();
            int currentIndex = 0;
            int keyIndex = 0;
            int keyZaehler = 0;
            if (!String.IsNullOrEmpty(key) && IsAllLetters(key))
                {
                for (int i = 0; i < message.Length; i++)
                {
                    char currentChar = Char.ToLower(message[i]);
                    if (Char.IsLetter(currentChar))
                    {
                        keyIndex = Array.IndexOf(alphabet, key[(keyZaehler % key.Length)].ToString());
                        currentIndex = Array.IndexOf(alphabet, currentChar.ToString());
                        //debugging
                        encPlainTextVig.Text = keyIndex.ToString();

                        int encryptedCharIndex = ((keyIndex + currentIndex) % 26);
                        if (Char.IsUpper(message[i]))
                        {
                            string upperChar = alphabet[encryptedCharIndex].ToUpper();
                            encryptedMessage += upperChar;
                        }
                        else
                        {
                            encryptedMessage += alphabet[encryptedCharIndex];
                        }
                        keyZaehler++;
                    }
                    else
                    {
                        encryptedMessage += currentChar;
                    }
                }
                encPlainTextVig.Text = encryptedMessage;
            }
            else
            {
                MessageBox.Show("Bitte geben Sie ein Schlüsselwort ein!");
            }
            MessageBox.Show("Text erfolgreich verschlüsselt!");

        }

        public static bool IsAllLetters(string s)
        {
            foreach (char c in s)
            {
                if (!Char.IsLetter(c))
                    return false;
            }
            return true;
        }

        private void keywordVig_TextChanged(object sender, EventArgs e)
              {
        
              }

        // Vigenere Decrypt
        private void decryptVig_Click(object sender, EventArgs e)
        {
            string[] alphabet = { "a", "b", "c", "d", "e", "f", "g", "h", "i", "j", "k", "l", "m", "n", "o", "p", "q", "r", "s", "t", "u", "v", "w", "x", "y", "z" };
            string encryptedMessage = "";
            string message = encPlainTextVig.Text;
            string key = keywordVig.Text.ToLower();
            int currentIndex = 0;
            int keyIndex = 0;
            int keyZaehler = 0;
            int encryptedCharIndex = 0;
            if (!String.IsNullOrEmpty(key) && IsAllLetters(key))
            {
                for (int i = 0; i < message.Length; i++)
                {
                    char currentChar = Char.ToLower(message[i]);
                    if (Char.IsLetter(currentChar))
                    {
                        keyIndex = Array.IndexOf(alphabet, key[(keyZaehler % key.Length)].ToString());
                        currentIndex = Array.IndexOf(alphabet, currentChar.ToString());

                        if (currentIndex - keyIndex>= 0)
                        {
                            encryptedCharIndex = ((currentIndex - keyIndex) % 26);
                        }
                        else
                        {
                            encryptedCharIndex = ((26+(currentIndex - keyIndex))) % 26;
                        }
                        decPlainTextVig.Text = encryptedCharIndex.ToString();
                        
                        if (Char.IsUpper(message[i]))
                        {
                            string upperChar = alphabet[encryptedCharIndex].ToUpper();
                            encryptedMessage += upperChar;
                        }
                        else
                        {
                            encryptedMessage += alphabet[Math.Abs(encryptedCharIndex)];
                        }
                        keyZaehler++;
                    }
                    else
                    {
                        encryptedMessage += currentChar;
                    }
                }
                decPlainTextVig.Text = encryptedMessage;
            }
            else
            {
                MessageBox.Show("Bitte geben Sie ein Schlüsselwort ein!");
            }
            MessageBox.Show("Text erfolgreich entschlüsselt!");
            //*/
        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        //Freimaurer Encrypt
        private void EncryptFrei_Click(object sender, EventArgs e)
        {
            String message = decTextFrei.Text;
            for (int i = 0; i < 300; i++)
            {
                tabPage3.Controls.Remove(pictureBox[i]);
                tabPage3.Controls.Remove(label[i]);
            }
            int posx = 240;
            int posy = 240;
            int counter = 0;
            int charcounter = 0;
            for (int i = 0; i < message.Length; i++)
            {
                if (char.IsLetter(message[i]) || message[i].Equals(' '))
                {
                    AddPictureBoxDynamically(posx, posy, charcounter, message[i].ToString());

                    charcounter++;
                    counter++;
                    posx += 30;
                    if (counter > 19)
                    {
                        counter = 0;
                        posy += 30;
                        posx = 240;
                    }
                }
                else if (char.IsDigit(message[i]))
                {
                    AddLabel(posx, posy, charcounter, message[i].ToString());

                    charcounter++;
                    counter++;
                    posx += 30;
                    if (counter > 19)
                    {
                        counter = 0;
                        posy += 30;
                        posx = 240;
                    }
                }
            }
        }
        private void decTextFrei_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        //Picturebox hinguzügen
        private void AddPictureBoxDynamically(int posx, int posy, int i, String letter)
        {
                letter = letter.ToUpper();
            char chr = letter[0];
            pictureBox[i] = new PictureBox();

            pictureBox[i].Name = "dynamicPictureBox" + (i + 1); ;
                pictureBox[i].Size = new System.Drawing.Size(30, 30);
                pictureBox[i].Location = new System.Drawing.Point(posx, posy);
                pictureBox[i].SizeMode = PictureBoxSizeMode.StretchImage;
                pictureBox[i].Image = (Image)Properties.Resources.ResourceManager.GetObject(letter);
                pictureBox[i].BringToFront();
                tabPage3.Controls.Add(pictureBox[i]);
                
        }
        private void AddLabel(int posx, int posy, int i, string digit)
        {
            label[i] = new Label();
            label[i].Text = digit;
            label[i].Name = "dynamicLabel" + (i + 1); ;
            label[i].Size = new System.Drawing.Size(30, 30);
            label[i].Location = new System.Drawing.Point(posx, posy);
            label[i].BringToFront();
            tabPage3.Controls.Add(label[i]);
        }

        //Freimaurer Decrypt
        private void button3_Click(object sender, EventArgs e)
        {
            pigpenDecText += "B";
            encTextFrei.Text = pigpenDecText;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Programm beenden?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void encTextFrei_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            pigpenDecText += "A";
            encTextFrei.Text = pigpenDecText;
        }


        private void button19_Click(object sender, EventArgs e)
        {
            pigpenDecText += "O";
            encTextFrei.Text = pigpenDecText;
        }


        private void button7_Click(object sender, EventArgs e)
        {
            pigpenDecText += "C";
            encTextFrei.Text = pigpenDecText;
        }

        private void button8_Click(object sender, EventArgs e)
        {
            pigpenDecText += "D";
            encTextFrei.Text = pigpenDecText;
        }

        private void button9_Click(object sender, EventArgs e)
        {
            pigpenDecText += "E";
            encTextFrei.Text = pigpenDecText;
        }

        private void button10_Click(object sender, EventArgs e)
        {
            pigpenDecText += "F";
            encTextFrei.Text = pigpenDecText;
        }

        private void button11_Click(object sender, EventArgs e)
        {
            pigpenDecText += "G";
            encTextFrei.Text = pigpenDecText;
        }

        private void button12_Click(object sender, EventArgs e)
        {
            pigpenDecText += "H";
            encTextFrei.Text = pigpenDecText;
        }

        private void button13_Click(object sender, EventArgs e)
        {
            pigpenDecText += "I";
            encTextFrei.Text = pigpenDecText;
        }
        private void button14_Click(object sender, EventArgs e)
        {
            pigpenDecText += "J";
            encTextFrei.Text = pigpenDecText;
        }
        private void button15_Click(object sender, EventArgs e)
        {
            pigpenDecText += "K";
            encTextFrei.Text = pigpenDecText;

        }

        private void button16_Click(object sender, EventArgs e)
        {
            pigpenDecText += "L";
            encTextFrei.Text = pigpenDecText;
        }

        private void button17_Click(object sender, EventArgs e)
        {
            pigpenDecText += "M";
            encTextFrei.Text = pigpenDecText;
        }

        private void button18_Click(object sender, EventArgs e)
        {
            pigpenDecText += "N";
            encTextFrei.Text = pigpenDecText;
        }

        private void button20_Click(object sender, EventArgs e)
        {
            pigpenDecText += "P";
            encTextFrei.Text = pigpenDecText;
        }

        private void button21_Click(object sender, EventArgs e)
        {
            pigpenDecText += "Q";
            encTextFrei.Text = pigpenDecText;
        }

        private void button22_Click(object sender, EventArgs e)
        {
            pigpenDecText += "R";
            encTextFrei.Text = pigpenDecText;
        }

        private void button23_Click(object sender, EventArgs e)
        {
            pigpenDecText += "S";
            encTextFrei.Text = pigpenDecText;
        }

        private void button24_Click(object sender, EventArgs e)
        {
            pigpenDecText += "T";
            encTextFrei.Text = pigpenDecText;
        }

        private void button25_Click(object sender, EventArgs e)
        {
            pigpenDecText += "U";
            encTextFrei.Text = pigpenDecText;
        }

        private void button26_Click(object sender, EventArgs e)
        {
            pigpenDecText += "V";
            encTextFrei.Text = pigpenDecText;
        }

        private void button27_Click(object sender, EventArgs e)
        {
            pigpenDecText += "W";
            encTextFrei.Text = pigpenDecText;
        }

        private void button28_Click(object sender, EventArgs e)
        {
            pigpenDecText += "X";
            encTextFrei.Text = pigpenDecText;
        }

        private void button29_Click(object sender, EventArgs e)
        {
            pigpenDecText += "Y";
            encTextFrei.Text = pigpenDecText;
        }

        private void button30_Click(object sender, EventArgs e)
        {
            pigpenDecText += "Z";
            encTextFrei.Text = pigpenDecText;
        }

        private void button31_Click(object sender, EventArgs e)
        {
            pigpenDecText += " ";
            encTextFrei.Text = pigpenDecText;
        }

        private void label32_Click(object sender, EventArgs e)
        {

        }

        private void button32_Click(object sender, EventArgs e)
        {
            pigpenDecText = "";
            encTextFrei.Text = "";
        }
    }
}
