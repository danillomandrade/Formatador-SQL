using PoorMansTSqlFormatterLib;
using PoorMansTSqlFormatterLib.Formatters;
using System;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace FormatadorSQLPro
{
    public partial class FormatadorSqlPro : Form
    {
        public FormatadorSqlPro()
        {
            InitializeComponent();
            sqlinput.KeyUp += sqlinput_KeyUp;
        }

        private void sqlinput_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter)
            {
                ColorirSql(sqlinput);
            }

            if (e.KeyCode == Keys.Enter && e.Control)
            {

                string sqlCorrigido = CorrigirQuebrasDeLinhaVB6(sqlinput.Text);
                sqlinput.Text = AjustarInMesmaLinha(FormatarSql(sqlCorrigido));
                ColorirSql(sqlinput);
            }
        }

        private string AjustarInMesmaLinha(string sqlFormatado)
        {
            // regex para encontrar um IN aberto seguido de números em várias linhas
            var regex = new Regex(
                @"IN\s*\(\s*((?:\d+\s*,\s*)*\d+\s*)\)",
                RegexOptions.IgnoreCase | RegexOptions.Multiline);

            // essa substituição já funciona para listas pequenas bem formatadas pelo formatter
            sqlFormatado = Regex.Replace(
                sqlFormatado,
                @"IN\s*\(\s*((?:[\s\d,]+))\)",
                m =>
                {
                    // captura todos os números e vírgulas ignorando quebras
                    string numeros = m.Groups[1].Value;
                    // remove novas linhas e espaços desnecessários
                    numeros = Regex.Replace(numeros, @"\s+", " ").Trim();
                    return $"IN ({numeros})";
                },
                RegexOptions.IgnoreCase | RegexOptions.Multiline);

            return sqlFormatado;
        }

        private void btn_formatar_Click_1(object sender, EventArgs e)
        {

            if (sqlinput.Text != "")
            {
                string sqlCorrigido = CorrigirQuebrasDeLinhaVB6(sqlinput.Text);
                string formatted = AjustarInMesmaLinha(FormatarSql(sqlCorrigido));

                sqlinput.Text = formatted;
                ColorirSql(sqlinput);

                Clipboard.SetText(sqlinput.Text);

                MessageBox.Show("SQL formatado e copiado para a área de transferência!",
                                "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private string CorrigirQuebrasDeLinhaVB6(string sql)
        {
            // 1 - Corrige quebra de linha logo após underscore
            sql = Regex.Replace(sql, @"_\s*\r?\n\s*", "_");

            // 2 - Corrige quebra de linha no meio de identificadores (palavras com letras, números e underscore)
            // Ex: V_EST_NF_E\nNT -> V_EST_NF_ENT
            sql = Regex.Replace(sql, @"([A-Z0-9_])\s*\r?\n\s*([A-Z0-9_])", "$1$2", RegexOptions.IgnoreCase);

            return sql;
        }

        private string FormatarSql(string sql)
        {
          //  var formatter = new PoorMansTSqlFormatterLib.Formatters.TSqlStandardFormatter();
            var manager = new SqlFormattingManager();

            string formattedSql = manager.Format(sql);

            return formattedSql;
        }

        private void btn_limpar_Click(object sender, EventArgs e)
        {
            sqlinput.Clear();
        }

        private void btn_salvar_Click(object sender, EventArgs e)
        {
            if (sqlinput.Text != "") 
            { 
                using (SaveFileDialog saveFileDialog = new SaveFileDialog())
                {
                    saveFileDialog.Filter = "SQL files (*.sql)|*.sql|All files (*.*)|*.*";
                    saveFileDialog.Title = "Salvar SQL formatado";
                    saveFileDialog.FileName = "query_formatada.sql";

                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        try
                        {
                            string sql = sqlinput.Text;
                            System.IO.File.WriteAllText(saveFileDialog.FileName, sql);
                            MessageBox.Show("SQL salvo com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Erro ao salvar o arquivo:\n{ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }

        private void ColorirSql(RichTextBox rtb)
        {
            rtb.SuspendLayout();

            int selStart = rtb.SelectionStart;
            int selLength = rtb.SelectionLength;

            rtb.SelectAll();
            rtb.SelectionColor = Color.Black;

            // Keywords
            string[] keywords = {
                "SELECT", "FROM", "WHERE", "INSERT", "INTO", "VALUES", "UPDATE", "SET", "DELETE",
                "INNER", "JOIN", "LEFT", "RIGHT", "FULL", "OUTER", "ON", "AS", "AND", "OR", "NOT", "NULL", "IS",
                "CREATE", "TABLE", "DROP", "ALTER", "ADD", "PRIMARY", "KEY", "FOREIGN", "CONSTRAINT",
                "BEGIN", "END", "DECLARE", "IF", "ELSE", "WHILE", "EXISTS", "DISTINCT", "TOP", "ORDER", "BY", "GROUP", "HAVING",
                "UNION", "ALL", "CASE", "WHEN", "THEN", "ELSE", "END"
            };

            // Funções
            string[] functions = {
                "GETDATE", "ISNULL", "ISNULL", "CAST", "CONVERT", "COUNT", "SUM", "MIN", "MAX", "AVG", "LEN", "LTRIM", "RTRIM", "SUBSTRING", "UPPER", "LOWER"
            };

            // Tipos de dados
            string[] datatypes = {
                "INT", "BIGINT", "SMALLINT", "TINYINT", "VARCHAR", "NVARCHAR", "CHAR", "NCHAR", "TEXT", "NTEXT", "DATETIME", "DATE", "TIME", "BIT", "DECIMAL", "NUMERIC", "FLOAT", "REAL"
            };

            void Pintar(string[] palavras, Color cor)
            {
                foreach (string palavra in palavras)
                {
                    Regex regex = new Regex(@"\b" + palavra + @"\b", RegexOptions.IgnoreCase);
                    foreach (Match m in regex.Matches(rtb.Text))
                    {
                        rtb.Select(m.Index, m.Length);
                        rtb.SelectionColor = cor;
                    }
                }
            }

            // aplica cores
            Pintar(keywords, Color.Blue);                       // keywords = azul
            Pintar(functions, Color.DeepPink);             // funções = rosa
            Pintar(datatypes, Color.Teal);                     // tipos de dados = teal

            // strings
            Regex regexString = new Regex(@"'[^']*'");
            foreach (Match m in regexString.Matches(rtb.Text))
            {
                rtb.Select(m.Index, m.Length);
                rtb.SelectionColor = Color.Brown;
            }

            // números
            Regex regexNumber = new Regex(@"\b\d+(\.\d+)?\b");
            foreach (Match m in regexNumber.Matches(rtb.Text))
            {
                rtb.Select(m.Index, m.Length);
                rtb.SelectionColor = Color.DarkOrange;
            }

            // comentários
            Regex regexComment = new Regex(@"--.*$", RegexOptions.Multiline);
            foreach (Match m in regexComment.Matches(rtb.Text))
            {
                rtb.Select(m.Index, m.Length);
                rtb.SelectionColor = Color.Green;
            }

            rtb.SelectionStart = selStart;
            rtb.SelectionLength = selLength;

            rtb.ResumeLayout();
        }

    }
}

