using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Complier_Project;

namespace JASON_Compiler
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox2.Clear();
            string Code=textBox1.Text.ToLower();
            // Run scanner
            Tiny_compiler.Start_Compiling(Code);

            // Show tokens
            PrintTokens();

            // Only parse if there are no scanning errors
            if (Tiny_compiler.Error_List.Count == 0)
            {
                // Parse the token stream
                Parser parser = new Parser();
                var root = parser.StartParsing(Tiny_compiler.TokenStream);

                // Show parse tree
                treeView1.Nodes.Add(Parser.PrintParseTree(root));
            }

            // Show errors
            PrintErrors();
        }
        void PrintTokens()
        {
            for (int i = 0; i < Tiny_compiler.TokenStream.Count; i++)
            {
               dataGridView1.Rows.Add(Tiny_compiler.TokenStream.ElementAt(i).lex, Tiny_compiler.TokenStream.ElementAt(i).token_type);
            }
        }

        void PrintErrors()
        {
            for(int i=0; i<Tiny_compiler.Error_List.Count; i++)
            {
                textBox2.Text += Tiny_compiler.Error_List[i] + Environment.NewLine;
            }
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            textBox2.Text = "";
            Tiny_compiler.TokenStream.Clear();
            dataGridView1.Rows.Clear();
            treeView1.Nodes.Clear();
            Errors.Error_List.Clear();
        }
        
    }
}
