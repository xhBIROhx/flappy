using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace flappy
{
    public partial class MainWindow : Window
	{
		private DispatcherTimer gameTimer = new DispatcherTimer();
		RotateTransform rotateTransform = new RotateTransform(0);
		Random rng = new Random();

		private double gravity = 0.5;
		private double velocity = 0;
		private double jumpStrength = -7.5;
		private int pipeSpeed = 3;

		private double birdTopPosition;

		private Rectangle[,] pipes;

		private int score = 0;
		private int distaceToPipe = 300;
		private bool rain = false;
		private bool fog = false;

		public MainWindow()
		{
			InitializeComponent();
			InitializeGame();
		}

		private void InitializeGame()
		{
			birdTopPosition = Canvas.GetTop(Bird);

			Bird.RenderTransform = rotateTransform;
			Bird.RenderTransformOrigin = new Point(0.5, 0.5);

			pipes = new Rectangle[4,2];
			pipes[0, 0] = top_pipe_1;
			pipes[1, 0] = top_pipe_2;
			pipes[2, 0] = top_pipe_3;
			pipes[3, 0] = top_pipe_4;
			pipes[0, 1] = bot_pipe_1;
			pipes[1, 1] = bot_pipe_2;
			pipes[2, 1] = bot_pipe_3;
			pipes[3, 1] = bot_pipe_4;

			gameTimer.Tick += GameLoop;
			gameTimer.Interval = TimeSpan.FromMilliseconds(16); //60 FPS
			gameTimer.Start();

			this.Focus();
		}

		private void GameLoop(object sender, EventArgs e)
        {
            AttemptChallange();
			MoveBird();
			MovePipes();
			CheckPipeBoundaries();
			txt.Text = $"Score: {score}";
			CheckBoundaries();
		}

		private void MoveBird()
		{
            velocity += gravity;
            birdTopPosition += velocity;

            Canvas.SetTop(Bird, birdTopPosition);
            rotateTransform.Angle = velocity / jumpStrength * -30;
        }

		private void MovePipes()
		{
			for (int i = 0; i < pipes.GetLength(0); i++)
			{
				Rectangle top = pipes[i, 0];
				Rectangle bot = pipes[i, 1];

				var nextPos = Canvas.GetLeft(top) - pipeSpeed;
				if (nextPos < -50)
				{
					Canvas.SetLeft(top, nextPos + (4 * 270));
					Canvas.SetLeft(bot, nextPos + (4 * 270));

					var topPos = rng.Next(50+100, 450-150);
					Canvas.SetTop(top, -topPos);
					Canvas.SetTop(bot, 550-topPos);
				}
				else
				{
					Canvas.SetLeft(top, nextPos);
					Canvas.SetLeft(bot, nextPos);
				}
			}
		}

		private void CheckPipeBoundaries()
		{
			distaceToPipe -= pipeSpeed;
			if (distaceToPipe <= 0)
			{
				distaceToPipe += 270;
				score += 1;
			}

            Rect birdHitbox = new Rect(
                Canvas.GetLeft(Bird)+3,
                Canvas.GetTop(Bird)+3,
                Bird.Width-3,
				Bird.Height-3
            );
            foreach (Rectangle pipe in pipes)
			{
				Rect pipeHitbox = new Rect(
					Canvas.GetLeft(pipe),
					Canvas.GetTop(pipe),
					pipe.Width, pipe.Height
				);
				if (birdHitbox.IntersectsWith(pipeHitbox))
				{
					GameOver();
					return;
				}
			}
        }

		private void OnKeyDown(object sender, KeyEventArgs e)
		{
			if (e.Key == Key.Space)
			{
				velocity = jumpStrength;
			}
		}

		private void CheckBoundaries()
		{
			if (birdTopPosition > GameCanvas.ActualHeight-30)
			{
				GameOver();
				return;
			}
			
			else if (birdTopPosition < 0)
			{
				GameOver();
				return;
			}
		}

		private void GameOver()
		{
			gameTimer.Stop();
			//ide majd még logika
		}
	
		private void AttemptChallange()
		{
			if (rng.Next(1000) == 0)
			{
				if (rain)
				{
					rain_overlay.Visibility = Visibility.Hidden;
					rain = false;
					jumpStrength *= 2;
				} else
				{
                    rain_overlay.Visibility = Visibility.Visible;
                    rain = true;
					jumpStrength /= 2;
                }
			}
            if (rng.Next(1000) == 0)
            {
				if (fog)
				{
					fog_overlay.Visibility = Visibility.Hidden;
					fog = false;
				} else
				{
                    fog_overlay.Visibility = Visibility.Visible;
                    fog = true;
                }
            }
        }

    }
}