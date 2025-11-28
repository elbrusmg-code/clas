using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab4
{
    internal class Rectangle
    {
        private  int _width;
        private  int _height;

        public void SetWidth(int width)
        {
            
                if (width <= 0)
                {
                    Console.WriteLine("Width must be positive.");
                    return;
                }
                _width = width;
        }  
        
        public void SetHeight(int height)
        {
            if (height <= 0)
            {
                Console.WriteLine("Height must be positive.");
                return;
            }
            _height = height;
        }

        public int GetArea()
        {
            return _width * _height;
        }
            

    }
}
