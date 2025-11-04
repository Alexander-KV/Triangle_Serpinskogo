using System;
using System.Drawing;
using System.Windows.Forms;

public partial class Form1 : Form
{
    public Form1()
    {
        this.ClientSize = new Size(1000, 800);     // Установка размера окна
        this.DoubleBuffered = true;                // Включаем двойную буферизацию
        this.Paint += new PaintEventHandler(Form_Paint); // Регистрация обработчика события перерисовки
    }

    private void Form_Paint(object sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;

        // Определяем вершины основного треугольника
        Point[] points =
        {
            new Point(this.Width / 2, 10),          // Верхняя вершина
            new Point(10, this.Height - 10),        // Нижняя левая вершина
            new Point(this.Width - 10, this.Height - 10) // Нижняя правая вершина
        };

        // Вызываем процедуру рисования с нужным уровнем детализации
        DrawSierpinski(g, points, 10);              // Глубина 5 обеспечивает хороший баланс детализации
    }

    private void DrawSierpinski(Graphics g, Point[] trianglePoints, int depth)
    {
        if (depth == 0)
        {
            g.DrawPolygon(Pens.Red, trianglePoints); // Черный контур для каждого треугольника
            return;
        }

        // Нахождение середин сторон текущего треугольника
        Point a = MidPoint(trianglePoints[0], trianglePoints[1]);
        Point b = MidPoint(trianglePoints[1], trianglePoints[2]);
        Point c = MidPoint(trianglePoints[2], trianglePoints[0]);

        // Рекурсивно рисуем каждую половину
        DrawSierpinski(g, new Point[] { trianglePoints[0], a, c }, depth - 1);
        DrawSierpinski(g, new Point[] { trianglePoints[1], a, b }, depth - 1);
        DrawSierpinski(g, new Point[] { trianglePoints[2], b, c }, depth - 1);
    }

    private Point MidPoint(Point p1, Point p2)
    {
        return new Point((p1.X + p2.X) / 2, (p1.Y + p2.Y) / 2); // Средняя точка двух вершин
    }
}

// Основной класс запуска приложения
static class Program
{
    [STAThread]
    static void main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new Form1()); // Запуск формы
    }
}