using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Laboratornaya6_Compil
{
    public partial class Compil : Form
    {
        private string currentFilePath = null;
        private bool isTextChanged = false;
        public Compil()
        {
            InitializeComponent();
            richTextBoxCompil.TextChanged += richTextBoxCompil_TextChanged;
            this.FormClosing += GUI_FormClosing;
            dataGridViewLexer.CellClick += dataGridViewLexer_CellClick;
            dataGridViewParser.CellClick += dataGridViewParser_CellClick;
            dataGridViewQuadruples.CellClick += dataGridViewGenerated_CellClick;
            dataGridViewPoliz.CellClick += dataGridViewGenerated_CellClick;

        }

        private void richTextBoxCompil_TextChanged(object sender, EventArgs e)
        {
            isTextChanged = true;
        }

        private void создатьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (splitContainer1.Visible && !string.IsNullOrWhiteSpace(richTextBoxCompil.Text))
            {
                DialogResult result = MessageBox.Show(
                    "Сохранить изменения перед созданием нового файла?",
                    "Создание нового файла",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    сохранитьToolStripMenuItem_Click(sender, e);
                }
                else if (result == DialogResult.Cancel)
                {
                    return;
                }
            }

            richTextBoxCompil.Clear();
            dataGridViewLexer.Rows.Clear();
            dataGridViewLexer.Columns.Clear();

            currentFilePath = null;

            isTextChanged = false;
        }

        private void открытьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
            openFileDialog.Title = "Открыть текстовый файл";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Читаем весь текст из выбранного файла
                    string fileContent = File.ReadAllText(openFileDialog.FileName);

                    splitContainer1.Visible = true;

                    // Вставляем текст в текстовое поле
                    richTextBoxCompil.Text = fileContent;

                    dataGridViewLexer.Rows.Clear();
                    dataGridViewLexer.Columns.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при открытии файла: " + ex.Message, "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void сохранитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Если новый файл, вызываем "Сохранить как"
            if (string.IsNullOrEmpty(currentFilePath))
            {
                сохранитьКакToolStripMenuItem_Click(sender, e);
            }
            else
            {
                try
                {
                    File.WriteAllText(currentFilePath, richTextBoxCompil.Text);
                    isTextChanged = false;

                    MessageBox.Show("Файл успешно сохранен!", "Сохранение",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при сохранении файла: " + ex.Message, "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void сохранитьКакToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!this.splitContainer1.Visible)
            {
                MessageBox.Show("Нет активного документа для сохранения.", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
                saveFileDialog.RestoreDirectory = true;

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        File.WriteAllText(saveFileDialog.FileName, richTextBoxCompil.Text);
                        currentFilePath = saveFileDialog.FileName;
                        isTextChanged = false;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при сохранении файла: " + ex.Message, "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (isTextChanged)
            {
                DialogResult result = MessageBox.Show(
                    "Сохранить изменения перед выходом?",
                    "Выход из программы",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    сохранитьToolStripMenuItem_Click(sender, e);

                    if (!isTextChanged)
                    {
                        Application.Exit();
                    }
                }
                else if (result == DialogResult.No)
                {
                    Application.Exit();
                }
            }
            else
            {
                Application.Exit();
            }
        }

        private void отменитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (richTextBoxCompil.CanUndo)
            {
                richTextBoxCompil.Undo();
            }
        }

        private void повторитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (richTextBoxCompil.CanRedo)
            {
                richTextBoxCompil.Redo();
            }
        }

        private void вырезатьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBoxCompil.Cut();
        }

        private void копироватьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBoxCompil.Copy();
        }

        private void вставитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBoxCompil.Paste();
        }

        private void удалитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Удаляем выделенный текст
            int selectionStart = richTextBoxCompil.SelectionStart;
            int selectionLength = richTextBoxCompil.SelectionLength;

            if (selectionLength > 0)
            {
                richTextBoxCompil.Text = richTextBoxCompil.Text.Remove(selectionStart, selectionLength);
                richTextBoxCompil.SelectionStart = selectionStart;
            }
        }

        private void выделитьВсеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBoxCompil.SelectAll();
        }

        private void cправкаToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string helpText = "СПРАВКА ПО ПРОГРАММЕ\n\n";
            helpText += "МЕНЮ «ФАЙЛ»:\n";
            helpText += "• Создать - создает новый пустой файл\n";
            helpText += "• Открыть - открывает существующий текстовый файл\n";
            helpText += "• Сохранить - сохраняет текущий файл\n";
            helpText += "• Сохранить как - сохраняет файл под новым именем\n";
            helpText += "• Выход - выход из программы с подтверждением сохранения\n\n";

            helpText += "МЕНЮ «ПРАВКА»:\n";
            helpText += "• Отменить - отменяет последнее действие\n";
            helpText += "• Повторить - повторяет отмененное действие\n";
            helpText += "• Вырезать - вырезает выделенный текст в буфер обмена\n";
            helpText += "• Копировать - копирует выделенный текст в буфер обмена\n";
            helpText += "• Вставить - вставляет текст из буфера обмена\n";
            helpText += "• Удалить - удаляет выделенный текст\n";
            helpText += "• Выделить все - выделяет весь текст в редакторе\n\n";

            helpText += "МЕНЮ «СПРАВКА»:\n";
            helpText += "• Вызов справки - описание функций\n";
            helpText += "• О программе - информация о программе";

            MessageBox.Show(helpText, "Справка", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string aboutText = "О ПРОГРАММЕ\n\n";
            aboutText += "Название: Текстовый редактор\n\n";
            aboutText += "Описание:\n";
            aboutText += "Интегрированная среда разработки (IDE) для компиляции и выполнения программ на языке программирования. \n";
            aboutText += "Приложение объединяет текстовый редактор исходного кода и исполнительную систему компилятора.\n\n";
            aboutText += "Автор: Комиссарова Юлия АП-326\n";
            aboutText += "Дисциплина: Теория формальных языков и компиляторов\n";
            aboutText += "Год: 2026\n\n";

            MessageBox.Show(aboutText, "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void toolStripButtonCreate_Click(object sender, EventArgs e)
        {
            создатьToolStripMenuItem_Click(sender, e);
        }

        private void toolStripButtonOpen_Click(object sender, EventArgs e)
        {
            открытьToolStripMenuItem_Click(sender, e);
        }

        private void toolStripButtonSave_Click(object sender, EventArgs e)
        {
            сохранитьToolStripMenuItem_Click(sender, e);
        }

        private void toolStripButtonBack_Click(object sender, EventArgs e)
        {
            отменитьToolStripMenuItem_Click(sender, e);
        }

        private void toolStripButtonForward_Click(object sender, EventArgs e)
        {
            повторитьToolStripMenuItem_Click(sender, e);
        }

        private void toolStripButtonCopy_Click(object sender, EventArgs e)
        {
            копироватьToolStripMenuItem_Click(sender, e);
        }

        private void toolStripButtonCut_Click(object sender, EventArgs e)
        {
            вырезатьToolStripMenuItem_Click(sender, e);
        }

        private void toolStripButtonPaste_Click(object sender, EventArgs e)
        {
            вставитьToolStripMenuItem_Click(sender, e);
        }

        private void toolStripButtonRun_Click(object sender, EventArgs e)
        {
            пускToolStripMenuItem_Click(sender, e);
        }

        private void toolStripButtonQuestion_Click(object sender, EventArgs e)
        {
            cправкаToolStripMenuItem_Click(sender, e);
        }

        private void toolStripButtonInformation_Click(object sender, EventArgs e)
        {
            оПрограммеToolStripMenuItem_Click(sender, e);
        }
        private void GUI_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (isTextChanged)
            {
                DialogResult result = MessageBox.Show(
                    "Сохранить изменения перед выходом?",
                    "Выход из программы",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    сохранитьToolStripMenuItem_Click(sender, e);

                    if (isTextChanged)
                    {
                        e.Cancel = true;
                    }
                }
                else if (result == DialogResult.Cancel)
                {
                    e.Cancel = true;
                }
            }
        }
        private void пускToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string text = richTextBoxCompil.Text;

            Scanner scanner = new Scanner();
            LexicalResult lexicalResult = scanner.Analyze(text);

            FillLexemeTable(lexicalResult.Tokens);
            FillErrorTable(lexicalResult.Errors);
            FillQuadrupleTable(new List<Quadruple>());
            FillPolizTable(new List<string>(), null, "ВПП не построено.");

            List<Token> parserTokens = lexicalResult.Tokens
                .Where(token => token.Type != TokenType.Error)
                .ToList();

            Parser parser = new Parser(parserTokens);
            ParseResult parseResult = parser.Parse();

            List<AnalysisError> allErrors = new List<AnalysisError>();
            allErrors.AddRange(lexicalResult.Errors);
            allErrors.AddRange(parseResult.Errors);

            if (allErrors.Count > 0)
            {
                FillErrorTable(allErrors);
                FillQuadrupleWarning("Тетрады не построены: обнаружены лексические или синтаксические ошибки.");
                FillPolizTable(new List<string>(), null, "ПОЛИЗ не построен: обнаружены лексические или синтаксические ошибки.");
                tabControlCompil.SelectedTab = Errors;
                return;
            }

            List<string> poliz = new List<string>();
            int? value = null;
            bool onlyNumbers = parserTokens.All(token => token.Type != TokenType.Identifier);
            string polizNote = "ПОЛИЗ не строится: выражение содержит идентификаторы.";

            if (onlyNumbers)
            {
                poliz = PolizBuilder.Build(parserTokens);
                polizNote = "";

                try
                {
                    value = PolizBuilder.Evaluate(poliz);
                }
                catch (Exception ex)
                {
                    allErrors.Add(new AnalysisError("Вычисление", "-", "-", ex.Message));
                    FillErrorTable(allErrors);
                    polizNote = "Значение не вычислено: ошибка вычисления.";
                }
            }

            FillErrorTable(allErrors);
            FillQuadrupleTable(parseResult.Quadruples);
            FillPolizTable(poliz, value, polizNote);
            tabControlCompil.SelectedTab = Quadruples;
        }

        private void FillLexemeTable(List<Token> tokens)
        {
            dataGridViewLexer.Rows.Clear();
            dataGridViewLexer.Columns.Clear();
            dataGridViewLexer.Columns.Add("Number", "N");
            dataGridViewLexer.Columns.Add("Code", "Код");
            dataGridViewLexer.Columns.Add("Value", "Лексема");
            dataGridViewLexer.Columns.Add("Location", "Позиция");

            for (int i = 0; i < tokens.Count; i++)
            {
                Token token = tokens[i];
                int rowIndex = dataGridViewLexer.Rows.Add(i + 1, token.GetCode(), token.Value, token.GetLocation());
                dataGridViewLexer.Rows[rowIndex].Tag = token;
            }
        }

        private void FillErrorTable(List<AnalysisError> errors)
        {
            dataGridViewParser.Rows.Clear();
            dataGridViewParser.Columns.Clear();
            dataGridViewParser.Columns.Add("Stage", "Этап");
            dataGridViewParser.Columns.Add("Fragment", "Фрагмент");
            dataGridViewParser.Columns.Add("Location", "Позиция");
            dataGridViewParser.Columns.Add("Message", "Описание");

            if (errors.Count == 0)
            {
                dataGridViewParser.Rows.Add("-", "-", "-", "Лексических и синтаксических ошибок не обнаружено.");
                return;
            }

            foreach (AnalysisError error in errors)
            {
                int rowIndex = dataGridViewParser.Rows.Add(error.Stage, error.Fragment, error.Location, error.Message);
                dataGridViewParser.Rows[rowIndex].Tag = error;
            }
        }

        private void FillQuadrupleTable(List<Quadruple> quadruples)
        {
            dataGridViewQuadruples.Rows.Clear();
            dataGridViewQuadruples.Columns.Clear();
            dataGridViewQuadruples.Columns.Add("Number", "N");
            dataGridViewQuadruples.Columns.Add("Op", "op");
            dataGridViewQuadruples.Columns.Add("Arg1", "arg1");
            dataGridViewQuadruples.Columns.Add("Arg2", "arg2");
            dataGridViewQuadruples.Columns.Add("Result", "result");

            if (quadruples.Count == 0)
            {
                dataGridViewQuadruples.Rows.Add("-", "-", "-", "-", "-");
                return;
            }

            for (int i = 0; i < quadruples.Count; i++)
            {
                Quadruple q = quadruples[i];
                int rowIndex = dataGridViewQuadruples.Rows.Add(i + 1, q.Op, q.Arg1, q.Arg2, q.Result);
                dataGridViewQuadruples.Rows[rowIndex].Tag = q;
            }
        }

        private void FillQuadrupleWarning(string message)
        {
            dataGridViewQuadruples.Rows.Clear();
            dataGridViewQuadruples.Columns.Clear();
            dataGridViewQuadruples.Columns.Add("Warning", "Предупреждение");
            dataGridViewQuadruples.Rows.Add(message);
        }

        private void FillPolizTable(List<string> poliz, int? value, string note)
        {
            dataGridViewPoliz.Rows.Clear();
            dataGridViewPoliz.Columns.Clear();
            dataGridViewPoliz.Columns.Add("Poliz", "ПОЛИЗ");
            dataGridViewPoliz.Columns.Add("Value", "Значение");
            dataGridViewPoliz.Columns.Add("Note", "Примечание");

            dataGridViewPoliz.Rows.Add(string.Join(" ", poliz), value.HasValue ? value.Value.ToString() : "-", note);
        }

        private void dataGridViewLexer_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            Token token = dataGridViewLexer.Rows[e.RowIndex].Tag as Token;
            if (token != null)
            {
                HighlightSourceFragment(token.Line, token.Column, token.Length);
            }
        }

        private void dataGridViewParser_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            AnalysisError error = dataGridViewParser.Rows[e.RowIndex].Tag as AnalysisError;
            if (error != null && error.Line > 0 && error.Column > 0)
            {
                HighlightSourceFragment(error.Line, error.Column, Math.Max(1, error.Length));
            }
        }

        private void dataGridViewGenerated_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            DataGridView grid = sender as DataGridView;
            if (grid == null || grid.Rows[e.RowIndex].Cells[e.ColumnIndex].Value == null)
            {
                return;
            }

            string fragment = grid.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString();

            if (grid == dataGridViewQuadruples)
            {
                Quadruple quadruple = grid.Rows[e.RowIndex].Tag as Quadruple;
                string columnName = grid.Columns[e.ColumnIndex].Name;
                Token token = quadruple != null ? quadruple.GetToken(columnName) : null;

                if (token != null)
                {
                    HighlightSourceFragment(token.Line, token.Column, token.Length);
                    return;
                }
            }

            HighlightFirstOccurrence(fragment);
        }

        private void HighlightSourceFragment(int line, int column, int length)
        {
            int startIndex = GetTextIndex(line, column);
            if (startIndex < 0)
            {
                return;
            }

            richTextBoxCompil.Focus();
            richTextBoxCompil.SelectionStart = startIndex;
            richTextBoxCompil.SelectionLength = Math.Min(length, richTextBoxCompil.TextLength - startIndex);
            richTextBoxCompil.ScrollToCaret();
        }

        private void HighlightFirstOccurrence(string fragment)
        {
            if (string.IsNullOrWhiteSpace(fragment) || fragment == "-")
            {
                return;
            }

            string candidate = fragment.Trim();
            if (candidate.Contains(" "))
            {
                candidate = candidate.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
            }

            if (string.IsNullOrWhiteSpace(candidate) || candidate.StartsWith("t"))
            {
                return;
            }

            int startIndex = richTextBoxCompil.Find(candidate, RichTextBoxFinds.MatchCase);
            if (startIndex >= 0)
            {
                richTextBoxCompil.Focus();
                richTextBoxCompil.SelectionStart = startIndex;
                richTextBoxCompil.SelectionLength = candidate.Length;
                richTextBoxCompil.ScrollToCaret();
            }
        }

        private int GetTextIndex(int targetLine, int targetColumn)
        {
            int line = 1;
            int column = 1;

            for (int i = 0; i < richTextBoxCompil.TextLength; i++)
            {
                if (line == targetLine && column == targetColumn)
                {
                    return i;
                }

                char current = richTextBoxCompil.Text[i];
                if (current == '\r')
                {
                    if (i + 1 < richTextBoxCompil.TextLength && richTextBoxCompil.Text[i + 1] == '\n')
                    {
                        i++;
                    }

                    line++;
                    column = 1;
                }
                else if (current == '\n')
                {
                    line++;
                    column = 1;
                }
                else
                {
                    column++;
                }
            }

            return line == targetLine && column == targetColumn ? richTextBoxCompil.TextLength : -1;
        }
        public enum TokenType
        {
            Identifier,
            Number,
            Operator,
            LeftParen,
            RightParen,
            Error
        }

        public class Token
        {
            public TokenType Type;
            public string Value;
            public int Line;
            public int Column;
            public int Length;

            public Token(TokenType type, string value, int line, int column, int length)
            {
                Type = type;
                Value = value;
                Line = line;
                Column = column;
                Length = length;
            }

            public string GetCode()
            {
                switch (Type)
                {
                    case TokenType.Identifier:
                        return "1";
                    case TokenType.Number:
                        return "2";
                    case TokenType.Operator:
                        switch (Value)
                        {
                            case "+": return "4";
                            case "-": return "5";
                            case "*": return "6";
                            case "/": return "7";
                            case "**": return "8";
                            case "//": return "9";
                            case "%": return "10";
                            default: return "?";
                        }
                    case TokenType.LeftParen:
                        return "11";
                    case TokenType.RightParen:
                        return "12";
                    case TokenType.Error:
                        return "ERROR";
                    default:
                        return "?";
                }
            }

            public string GetLocation()
            {
                return "строка " + Line + ", столбец " + Column;
            }
        }

        public class AnalysisError
        {
            public string Stage;
            public string Fragment;
            public string Location;
            public string Message;
            public int Line;
            public int Column;
            public int Length;

            public AnalysisError(string stage, string fragment, string location, string message, int line = 0, int column = 0, int length = 1)
            {
                Stage = stage;
                Fragment = fragment;
                Location = location;
                Message = message;
                Line = line;
                Column = column;
                Length = length;
            }
        }

        public class LexicalResult
        {
            public List<Token> Tokens = new List<Token>();
            public List<AnalysisError> Errors = new List<AnalysisError>();
        }

        public class ParseResult
        {
            public List<Quadruple> Quadruples = new List<Quadruple>();
            public List<AnalysisError> Errors = new List<AnalysisError>();
        }

        public class Quadruple
        {
            public string Op;
            public string Arg1;
            public string Arg2;
            public string Result;
            public Token OpToken;
            public Token Arg1Token;
            public Token Arg2Token;

            public Quadruple(string op, string arg1, string arg2, string result, Token opToken, Token arg1Token, Token arg2Token)
            {
                Op = op;
                Arg1 = arg1;
                Arg2 = arg2;
                Result = result;
                OpToken = opToken;
                Arg1Token = arg1Token;
                Arg2Token = arg2Token;
            }

            public Token GetToken(string columnName)
            {
                switch (columnName)
                {
                    case "Op":
                        return OpToken;
                    case "Arg1":
                        return Arg1Token;
                    case "Arg2":
                        return Arg2Token;
                    default:
                        return null;
                }
            }
        }

        public class ParseValue
        {
            public string Name;
            public Token SourceToken;

            public ParseValue(string name, Token sourceToken)
            {
                Name = name;
                SourceToken = sourceToken;
            }
        }

        public class Scanner
        {
            public LexicalResult Analyze(string text)
            {
                LexicalResult result = new LexicalResult();

                int i = 0;
                int line = 1;
                int column = 1;

                while (i < text.Length)
                {
                    char c = text[i];

                    // ПРОБЕЛЫ
                    if (char.IsWhiteSpace(c))
                    {
                        if (c == '\n')
                        {
                            line++;
                            column = 1;
                        }
                        else
                        {
                            column++;
                        }

                        i++;
                        continue;
                    }

                    // ЧИСЛА
                    if (char.IsDigit(c))
                    {
                        int startColumn = column;
                        string number = "";

                        while (i < text.Length && char.IsDigit(text[i]))
                        {
                            number += text[i];
                            i++;
                            column++;
                        }

                        result.Tokens.Add(new Token(TokenType.Number, number, line, startColumn, number.Length));
                        continue;
                    }

                    // ИДЕНТИФИКАТОРЫ
                    if (char.IsLetter(c))
                    {
                        int startColumn = column;
                        string id = "";

                        while (i < text.Length &&
                               (char.IsLetterOrDigit(text[i]) || text[i] == '_'))
                        {
                            id += text[i];
                            i++;
                            column++;
                        }

                        result.Tokens.Add(new Token(TokenType.Identifier, id, line, startColumn, id.Length));
                        continue;
                    }

                    // **
                    if (i + 1 < text.Length && text.Substring(i, 2) == "**")
                    {
                        result.Tokens.Add(new Token(TokenType.Operator, "**", line, column, 2));

                        i += 2;
                        column += 2;

                        continue;
                    }

                    // //
                    if (i + 1 < text.Length && text.Substring(i, 2) == "//")
                    {
                        result.Tokens.Add(new Token(TokenType.Operator, "//", line, column, 2));

                        i += 2;
                        column += 2;

                        continue;
                    }

                    // ОПЕРАТОРЫ
                    if ("+-*/%".Contains(c))
                    {
                        result.Tokens.Add(new Token(TokenType.Operator, c.ToString(), line, column, 1));

                        i++;
                        column++;

                        continue;
                    }

                    if (c == '(')
                    {
                        result.Tokens.Add(new Token(TokenType.LeftParen, c.ToString(), line, column, 1));

                        i++;
                        column++;

                        continue;
                    }

                    if (c == ')')
                    {
                        result.Tokens.Add(new Token(TokenType.RightParen, c.ToString(), line, column, 1));

                        i++;
                        column++;

                        continue;
                    }

                    int errorColumn = column;
                    string invalidFragment = "";

                    while (i < text.Length && !char.IsWhiteSpace(text[i]) && !IsValidLexemeStart(text, i))
                    {
                        invalidFragment += text[i];
                        i++;
                        column++;
                    }

                    result.Errors.Add(new AnalysisError(
                        "Лексический",
                        invalidFragment,
                        "строка " + line + ", столбец " + errorColumn,
                        "Недопустимый фрагмент.",
                        line,
                        errorColumn,
                        invalidFragment.Length));
                    result.Tokens.Add(new Token(TokenType.Error, invalidFragment, line, errorColumn, invalidFragment.Length));
                }

                return result;
            }

            private bool IsValidLexemeStart(string text, int index)
            {
                char c = text[index];

                if (char.IsLetterOrDigit(c) || "+-*/%()".Contains(c))
                {
                    return true;
                }

                return index + 1 < text.Length && (text.Substring(index, 2) == "**" || text.Substring(index, 2) == "//");
            }
        }

        public class Parser
        {
            private readonly List<Token> tokens;
            private int position = 0;
            private readonly ParseResult result = new ParseResult();
            private int tempCounter = 1;

            public Parser(List<Token> tokens)
            {
                this.tokens = tokens;
            }

            public ParseResult Parse()
            {
                if (tokens.Count == 0)
                {
                    result.Errors.Add(new AnalysisError("Синтаксический", "-", "начало строки", "Ожидалось выражение."));
                    return result;
                }

                ParseE(); 

                while (CurrentToken != null)
                {
                    if (CurrentToken.Type == TokenType.RightParen)
                    {
                        AddError(CurrentToken, "Лишняя закрывающая скобка.");
                        Next();
                        continue;
                    }

                    if (CurrentToken.Type == TokenType.Operator)
                    {
                        if (CurrentToken.Value == "+" || CurrentToken.Value == "-")
                        {
                            Next();
                            ParseT();
                        }
                        else
                        {
                            Next();
                            ParseF();
                        }
                        continue;
                    }

                    AddError(CurrentToken, "Лишняя лексема после завершения выражения.");
                    Next();
                }

                return result;
            }

            private Token CurrentToken => position < tokens.Count ? tokens[position] : null;

            private void Next() => position++;

            private string NewTemp() => "t" + tempCounter++;

            private void AddError(Token token, string message)
            {
                result.Errors.Add(new AnalysisError("Синтаксический", token.Value, token.GetLocation(), message, token.Line, token.Column, token.Length));
            }

            // E → T A
            private ParseValue ParseE()
            {
                return ParseA(ParseT());
            }

            // A → ε | + T A | - T A
            private ParseValue ParseA(ParseValue left)
            {
                if (CurrentToken != null && (CurrentToken.Value == "+" || CurrentToken.Value == "-"))
                {
                    Token opToken = CurrentToken;
                    string op = opToken.Value;
                    Next();

                    ParseValue right = ParseT();
                    string temp = NewTemp();
                    result.Quadruples.Add(new Quadruple(op, left.Name, right.Name, temp, opToken, left.SourceToken, right.SourceToken));

                    return ParseA(new ParseValue(temp, null));
                }
                return left;
            }

            // T → F B
            private ParseValue ParseT()
            {
                return ParseB(ParseF());
            }

            // B → ε | * F B | / F B | // F B | % F B | ** F B
            private ParseValue ParseB(ParseValue left)
            {
                if (CurrentToken != null && (CurrentToken.Value == "*" ||
                                              CurrentToken.Value == "/" ||
                                              CurrentToken.Value == "//" ||
                                              CurrentToken.Value == "%" ||
                                              CurrentToken.Value == "**"))
                {
                    Token opToken = CurrentToken;
                    string op = opToken.Value;
                    Next();

                    ParseValue right = ParseF();
                    string temp = NewTemp();
                    result.Quadruples.Add(new Quadruple(op, left.Name, right.Name, temp, opToken, left.SourceToken, right.SourceToken));

                    // Рекурсивный вызов для обработки следующих операторов
                    return ParseB(new ParseValue(temp, null));
                }
                return left;
            }

            // F → num | id | ( E )
            private ParseValue ParseF()
            {
                if (CurrentToken == null)
                {
                    result.Errors.Add(new AnalysisError("Синтаксический", "-", "конец строки", "Ожидался операнд."));
                    return new ParseValue("?", null);
                }
                if (CurrentToken.Type == TokenType.Operator)
                {
                    while (CurrentToken != null && CurrentToken.Type == TokenType.Operator)
                    {
                        AddError(CurrentToken, "Лишний оператор. Ожидался операнд: число, идентификатор или выражение в скобках.");
                        Next();
                    }

                    if (CurrentToken != null && IsOperandStart(CurrentToken))
                        return ParseF();

                    return new ParseValue("?", null);
                }
                if (CurrentToken.Type == TokenType.RightParen)
                {
                    AddError(CurrentToken, "Лишняя закрывающая скобка. Ожидался операнд: число, идентификатор или выражение в скобках.");
                    Next();

                    if (CurrentToken != null && IsOperandStart(CurrentToken))
                        return ParseF();

                    return new ParseValue("?", null);
                }

                if (CurrentToken.Type == TokenType.Number)
                {
                    Token token = CurrentToken;
                    string value = token.Value;
                    Next();
                    return new ParseValue(value, token);
                }

                if (CurrentToken.Type == TokenType.Identifier)
                {
                    Token token = CurrentToken;
                    string value = token.Value;
                    Next();
                    return new ParseValue(value, token);
                }

                if (CurrentToken.Type == TokenType.LeftParen)
                {
                    Token openParen = CurrentToken;
                    Next();

                    ParseValue expr = ParseE();

                    if (CurrentToken == null || CurrentToken.Type != TokenType.RightParen)
                    {
                        result.Errors.Add(new AnalysisError("Синтаксический", openParen.Value, openParen.GetLocation(),
                            "Нет закрывающей скобки.", openParen.Line, openParen.Column, openParen.Length));
                        return expr;
                    }

                    Next();
                    return expr;
                }

                AddError(CurrentToken, "Ожидался операнд: число, идентификатор или выражение в скобках.");
                Next();
                return new ParseValue("?", null);
            }

            private bool IsOperandStart(Token token)
            {
                return token.Type == TokenType.Number ||
                       token.Type == TokenType.Identifier ||
                       token.Type == TokenType.LeftParen;
            }
        }

        public static class PolizBuilder
        {
            private static readonly Dictionary<string, int> Priority = new Dictionary<string, int>()
            {
                {"+", 1},
                {"-", 1},
                {"*", 2},
                {"/", 2},
                {"//", 2},
                {"%", 2},
                {"**", 2}
            };

            public static List<string> Build(List<Token> tokens)
            {
                List<string> output = new List<string>();
                Stack<string> stack = new Stack<string>();

                foreach (Token token in tokens)
                {
                    if (token.Type == TokenType.Number || token.Type == TokenType.Identifier)
                    {
                        output.Add(token.Value);
                    }
                    else if (token.Type == TokenType.LeftParen)
                    {
                        stack.Push(token.Value);
                    }
                    else if (token.Type == TokenType.RightParen)
                    {
                        while (stack.Count > 0 && stack.Peek() != "(")
                        {
                            output.Add(stack.Pop());
                        }

                        if (stack.Count > 0)
                        {
                            stack.Pop();
                        }
                    }
                    else
                    {
                        while (stack.Count > 0 &&
                               stack.Peek() != "(" &&
                               Priority[stack.Peek()] >= Priority[token.Value])
                        {
                            output.Add(stack.Pop());
                        }

                        stack.Push(token.Value);
                    }
                }

                while (stack.Count > 0)
                {
                    output.Add(stack.Pop());
                }

                return output;
            }

            public static int Evaluate(List<string> poliz)
            {
                Stack<int> stack = new Stack<int>();

                foreach (string token in poliz)
                {
                    if (int.TryParse(token, out int num))
                    {
                        stack.Push(num);
                    }
                    else
                    {
                        if (stack.Count < 2)
                        {
                            throw new InvalidOperationException("Недостаточно операндов для операции " + token + ".");
                        }

                        int b = stack.Pop();
                        int a = stack.Pop();

                        if ((token == "/" || token == "//" || token == "%") && b == 0)
                        {
                            throw new DivideByZeroException("Деление на ноль.");
                        }

                        switch (token)
                        {
                            case "+":
                                stack.Push(a + b);
                                break;

                            case "-":
                                stack.Push(a - b);
                                break;

                            case "*":
                                stack.Push(a * b);
                                break;

                            case "/":
                                stack.Push(a / b);
                                break;

                            case "//":
                                stack.Push(a / b);
                                break;

                            case "%":
                                stack.Push(a % b);
                                break;

                            case "**":
                                stack.Push((int)Math.Pow(a, b));
                                break;
                        }
                    }
                }

                if (stack.Count != 1)
                {
                    throw new InvalidOperationException("Некорректное выражение для вычисления.");
                }

                return stack.Pop();
            }
        }
    }
}
