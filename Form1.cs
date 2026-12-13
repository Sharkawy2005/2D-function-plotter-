using System;
using System.Collections.Generic;
using System.Drawing;   //a library implemented to help in the drawings (shapes, graphs, etc..)
using System.Windows.Forms;
using org.mariuszgromada.math.mxparser; //a library implemented for parsing strings 

namespace FunctionPlotter
{
    public partial class Form1 : Form
    {

        private List<FunctionToPlot> functions = new List<FunctionToPlot>();    // Store all functions to draw

        
        private double xMin = -10, xMax = 10;   // Viewport settings (what range of x and y to show)
        private double yMin = -10, yMax = 10;   // Viewport settings (what range of x and y to show)

        private Color[] colors = { Color.Blue, Color.Red, Color.Green, Color.Purple, Color.Orange };
        private int colorIndex = 0;

        public Form1()
        {
            InitializeComponent();

            // EVENT-DRIVEN PROGRAMMING: We connect GUI actions to code methods.
            btnPlot.Click += btnPlot_Click;
            btnClear.Click += btnClear_Click;
        }
        private void btnPlot_Click(object sender, EventArgs e)
        {
            string equation = txtEquation.Text.Trim();  // Get the text from the TextBox and remove empty spaces at the ends

            if (string.IsNullOrEmpty(equation)) //empty input error handling 
            {
                MessageBox.Show("Please enter an equation!");
                return;
            }

            FunctionToPlot func = new FunctionToPlot(equation, colors[colorIndex % colors.Length]); // Create a new function with the equation
            functions.Add(func);
            colorIndex++;

            DrawGraph();    // Redraw everything
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            functions.Clear();
            colorIndex = 0;
            DrawGraph();
        }

        // THE MAIN DRAWING METHOD
        private void DrawGraph()
        {
            Bitmap bmp = new Bitmap(pnlGraph.Width, pnlGraph.Height);   // Create an invisible image (Bitmap) in the computer's memory
            Graphics g = Graphics.FromImage(bmp);   // Get a "Graphics" object, which acts like a digital pen/brush to draw on the bitmap

            g.Clear(Color.White);   // Fill background white

            DrawGrid(g);    // Draw grid and axes

            foreach (var func in functions) // Draw each function
            {
                DrawFunction(g, func);
            }

            pnlGraph.BackgroundImage = bmp; // Show the bitmap on the panel

            g.Dispose();    // Clean up
        }

        private void DrawGrid(Graphics g)
        {
            Pen gridPen = new Pen(Color.LightGray, 1);
            Pen axisPen = new Pen(Color.Black, 2);

            for (double x = Math.Ceiling(xMin); x <= xMax; x++) // Draw vertical grid lines
            {
                int screenX = MathToScreenX(x);
                g.DrawLine(gridPen, screenX, 0, screenX, pnlGraph.Height);
            }

            for (double y = Math.Ceiling(yMin); y <= yMax; y++) // Draw horizontal grid lines
            {
                int screenY = MathToScreenY(y);
                g.DrawLine(gridPen, 0, screenY, pnlGraph.Width, screenY);
            }

            int yAxisScreen = MathToScreenY(0); // Draw X axis (y=0)
            g.DrawLine(axisPen, 0, yAxisScreen, pnlGraph.Width, yAxisScreen);

            int xAxisScreen = MathToScreenX(0); // Draw Y axis (x=0)
            g.DrawLine(axisPen, xAxisScreen, 0, xAxisScreen, pnlGraph.Height);
        }

        private void DrawFunction(Graphics g, FunctionToPlot func)
        {
            Pen pen = new Pen(func.Color, 2);

            double step = (xMax - xMin) / 1000; // 1000 points for smooth line

            double prevX = xMin;
            double prevY = func.Evaluate(xMin);

            for (double x = xMin + step; x <= xMax; x += step)
            {
                double y = func.Evaluate(x);

                // Only draw if both points are valid numbers
                if (!double.IsNaN(prevY) && !double.IsNaN(y) &&
                    !double.IsInfinity(prevY) && !double.IsInfinity(y))
                {
                    int screenX1 = MathToScreenX(prevX);
                    int screenY1 = MathToScreenY(prevY);
                    int screenX2 = MathToScreenX(x);
                    int screenY2 = MathToScreenY(y);

                    g.DrawLine(pen, screenX1, screenY1, screenX2, screenY2);
                }

                prevX = x;
                prevY = y;
            }
        }

        private void btnPlot_Click_1(object sender, EventArgs e)
        {

        }

        private void btnClear_Click_1(object sender, EventArgs e)
        {

        }

        // Convert math X coordinate to screen X pixel
        private int MathToScreenX(double mathX)
        {
            return (int)((mathX - xMin) / (xMax - xMin) * pnlGraph.Width);
        }

        // Convert math Y coordinate to screen Y pixel
        private int MathToScreenY(double mathY)
        {
            // Note: Screen Y goes DOWN, math Y goes UP, so we invert
            return (int)((yMax - mathY) / (yMax - yMin) * pnlGraph.Height);
        }
    }

    // CLASS TO STORE EACH FUNCTION
    public class FunctionToPlot
    {
        private org.mariuszgromada.math.mxparser.Expression compiledFormula;  // FIXED: Fully qualified name
        private Argument xVariable;

        public Color Color { get; private set; }
        public string Equation { get; private set; }

        public FunctionToPlot(string equation, Color color)
        {
            Equation = equation;
            Color = color;

            // Create the parser
            xVariable = new Argument("x");
            compiledFormula = new org.mariuszgromada.math.mxparser.Expression(equation, xVariable);  // FIXED: Fully qualified name
        }

        // Evaluate the function at a given x value
        public double Evaluate(double x)
        {
            xVariable.setArgumentValue(x);  // FIXED: Use method instead of property
            return compiledFormula.calculate();
        }
    }
}
