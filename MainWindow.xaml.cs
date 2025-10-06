using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace pendulumeffect
{
    public partial class MainWindow : Window
    {
        private const int PendulumCount = 10;
        private const double OriginY = 50;
        private const double OriginX = 250; // Centered for 500x500 window
        private const double BobRadius = 15;
        private readonly List<PendulumPrefab> pendulums = new();
        private readonly List<Ellipse> bobs = new();
        private readonly List<Line> rods = new();

        private readonly Brush[] rodColors = new Brush[]
        {
            Brushes.Red, Brushes.Orange, Brushes.Yellow, Brushes.Green, Brushes.Blue,
            Brushes.Indigo, Brushes.Violet, Brushes.Cyan, Brushes.Magenta, Brushes.Lime
        };

        private bool isDragging = false;
        private int draggedIndex = -1;

        private DateTime lastFrameTime;

        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
            Closed += MainWindow_Closed;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            var canvas = PendulumCanvas;
            canvas.Children.Clear();

            for (int i = 0; i < PendulumCount; i++)
            {
                double length = 120 + i * 8; // Only length varies
                double angle = Math.PI / 6; // 30 degrees
                pendulums.Add(new PendulumPrefab(OriginX, OriginY, length, angle, BobRadius, rodColors[i % rodColors.Length]));

                canvas.Children.Add(pendulums[i].Rod);
                canvas.Children.Add(pendulums[i].Bob);

                bobs.Add(pendulums[i].Bob);

                bobs[i].MouseLeftButtonDown += Bob_MouseLeftButtonDown;
                bobs[i].MouseLeftButtonUp += Bob_MouseLeftButtonUp;
                bobs[i].MouseMove += Bob_MouseMove;
            }

            lastFrameTime = DateTime.Now;
            CompositionTarget.Rendering += Timer_Tick;
        }

        private void MainWindow_Closed(object sender, EventArgs e)
        {
            CompositionTarget.Rendering -= Timer_Tick;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            DateTime now = DateTime.Now;
            double dt = (now - lastFrameTime).TotalSeconds;
            lastFrameTime = now;

            double speedFactor = 3.0; // Increase this for even faster animation
            double gravity = 100.0;    // Higher gravity for faster swing
            double damping = 1.0;     // No damping, pendulums swing forever

            for (int i = 0; i < pendulums.Count; i++)
            {
                var p = pendulums[i];

                p.OriginX = OriginX;
                p.OriginY = OriginY;

                if (!(isDragging && i == draggedIndex))
                {
                    p.UpdatePhysics(gravity, damping, dt * speedFactor);
                }

                p.UpdateVisual(PendulumCanvas);
            }
        }

        private void Bob_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            isDragging = true;
            draggedIndex = bobs.IndexOf((Ellipse)sender);
            Mouse.Capture((Ellipse)sender);
        }

        private void Bob_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (isDragging && draggedIndex != -1)
            {
                double angle = pendulums[draggedIndex].Angle;
                for (int i = 0; i < pendulums.Count; i++)
                {
                    pendulums[i].Angle = angle;
                    pendulums[i].AngularVelocity = 0.0;
                }
            }
            isDragging = false;
            draggedIndex = -1;
            Mouse.Capture(null);
        }

        private void Bob_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging && draggedIndex != -1 && e.LeftButton == MouseButtonState.Pressed)
            {
                Point mousePos = e.GetPosition(PendulumCanvas);
                double dx = mousePos.X - OriginX;
                double dy = mousePos.Y - OriginY;
                double angle = Math.Atan2(dx, dy);

                pendulums[draggedIndex].Angle = angle;
                pendulums[draggedIndex].AngularVelocity = 0.0;
            }
        }
    }

    public class PendulumPrefab
    {
        public double Length { get; set; }
        public double Angle { get; set; }
        public double AngularVelocity { get; set; }
        public double OriginX { get; set; }
        public double OriginY { get; set; }
        public double BobRadius { get; set; }
        public Brush RodColor { get; set; }
        public Line Rod { get; }
        public Ellipse Bob { get; }

        public PendulumPrefab(double originX, double originY, double length, double angle, double bobRadius, Brush rodColor)
        {
            Length = length;
            Angle = angle;
            AngularVelocity = 0;
            OriginX = originX;
            OriginY = originY;
            BobRadius = bobRadius;
            RodColor = rodColor;

            Rod = new Line
            {
                Stroke = rodColor,
                StrokeThickness = 2
            };
            Bob = new Ellipse
            {
                Width = bobRadius * 2,
                Height = bobRadius * 2,
                Stroke = rodColor,
                StrokeThickness = 2,
                Fill = null
            };
        }

        public void UpdatePhysics(double gravity, double damping, double dt)
        {
            double angularAcc = -gravity / Length * Math.Sin(Angle);
            AngularVelocity += angularAcc * dt;
            AngularVelocity *= damping;
            Angle += AngularVelocity * dt;
        }

        public void UpdateVisual(Canvas canvas)
        {
            double x = OriginX + Length * Math.Sin(Angle);
            double y = OriginY + Length * Math.Cos(Angle);

            Rod.X1 = OriginX;
            Rod.Y1 = OriginY;
            Rod.X2 = x;
            Rod.Y2 = y;

            Bob.Width = BobRadius * 2;
            Bob.Height = BobRadius * 2;
            Canvas.SetLeft(Bob, x - BobRadius);
            Canvas.SetTop(Bob, y - BobRadius);
        }
    }
}