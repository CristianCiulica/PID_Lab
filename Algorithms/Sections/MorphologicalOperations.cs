using System;
using System.Collections.Generic;
using System.Drawing;
using Emgu.CV;
using Emgu.CV.Structure;

namespace Algorithms.Sections
{
    public class MorphologicalOperations
    {
        public static Image<Bgr, byte> ConnectedComponents(Image<Gray, byte> binary)
        {
            var labels = new int[binary.Height + 2, binary.Width + 2];
            for (int y = 0; y < binary.Height; y++)
                for (int x = 0; x < binary.Width; x++)
                    if (binary.Data[y, x, 0] == 255)
                        labels[y + 1, x + 1] = -1;

            var queue = new Queue<(int y, int x)>();
            int label = 0;
            for (int y = 1; y <= binary.Height; y++)
            {
                for (int x = 1; x <= binary.Width; x++)
                {
                    if (labels[y, x] != -1)
                        continue;

                    labels[y, x] = ++label;
                    queue.Enqueue((y, x));
                    while (queue.Count > 0)
                    {
                        var current = queue.Dequeue();
                        for (int ny = current.y - 1; ny <= current.y + 1; ny++)
                        {
                            for (int nx = current.x - 1; nx <= current.x + 1; nx++)
                            {
                                if (labels[ny, nx] != -1)
                                    continue;

                                labels[ny, nx] = label;
                                queue.Enqueue((ny, nx));
                            }
                        }
                    }
                }
            }

            Color[] colors = new Color[label + 1];
            colors[0] = Color.FromArgb(0, 0, 0);
            var usedColors = new HashSet<Color> { colors[0] };
            for (int id = 1; id <= label; id++)
            {
                Color color;
                do
                {
                    int red = Random.Shared.Next(256);
                    int green = Random.Shared.Next(256);
                    int blue = Random.Shared.Next(256);
                    color = Color.FromArgb(red, green, blue);
                } while (!usedColors.Add(color));
                colors[id] = color;
            }

            var result = new Image<Bgr, byte>(binary.Size);
            for (int y = 0; y < binary.Height; y++)
            {
                for (int x = 0; x < binary.Width; x++)
                {
                    int id = labels[y + 1, x + 1];
                    var selectedColor = colors[id];
                    result.Data[y, x, 0] = selectedColor.B;
                    result.Data[y, x, 1] = selectedColor.G;
                    result.Data[y, x, 2] = selectedColor.R;
                }
            }
            return result;
        }
    }
}
