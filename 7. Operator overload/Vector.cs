using System;
using System.Collections.Generic;
using System.Text;

namespace _7._Operator_overload
{
    public class Vector
    {
        public Vector(int x, int y, int z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public Vector()
        {
            X = 1;
            Y = 1;
            Z = 1;
        }
        public int X { get; set; }
        public int Y { get; set; }
        public int Z { get; set; }

        // comparison
        public static bool operator >(Vector v1, Vector v2)
        {
            return v1.X > v2.X && v1.Y > v2.Y && v1.Z > v2.Z;
        }
        public static bool operator <(Vector v1, Vector v2)
        {
            return v1.X > v2.X && v1.Y > v2.Y && v1.Z > v2.Z;
        }
        public static bool operator >=(Vector v1, Vector v2)
        {
            return v1.X >= v2.X && v1.Y >= v2.Y && v1.Z >= v2.Z;
        }
        public static bool operator <=(Vector v1, Vector v2)
        {
            return v1.X <= v2.X && v1.Y <= v2.Y && v1.Z <= v2.Z;
        }
        public static bool operator !=(Vector v1, Vector v2)
        {
            return v1.X != v2.X && v1.Y != v2.Y && v1.Z != v2.Z;
        }
        public static bool operator ==(Vector v1, Vector v2)
        {
            return v1.X == v2.X && v1.Y == v2.Y && v1.Z == v2.Z;
        }

        // arithmetic
        public static Vector operator +(Vector v1, Vector v2)
        {
            Vector vector = new Vector()
            {
                X = v1.X + v2.X,
                Y = v1.Y + v2.Z,
                Z = v1.Z + v2.Z
            };
            return vector;
        }
        public static Vector operator -(Vector v1, Vector v2)
        {
            Vector vector = new Vector()
            {
                X = v1.X - v2.X,
                Y = v1.Y - v2.Z,
                Z = v1.Z - v2.Z
            };
            return vector;
        }
        public static int operator *(Vector v1, Vector v2)
        {
            return v1.X * v2.X + v1.Y * v2.Y + v1.Z * v2.Z;
        }

        public static Vector operator /(Vector v, int number)
        {
            Vector vector = new Vector()
            {
                X = v.X /number,
                Y = v.Y /number,
                Z = v.Z /number
            };
            return vector;
        }

        public override string ToString()
        {
            return $"({X}; {Y}; {Z})";
        }

        public override bool Equals(object? obj)
        {
            if (obj is Vector vector)
            {
                return this.X == vector.X && this.Y == vector.Y && this.Z == vector.Z;
            }
            return false;
        }
    }
}
