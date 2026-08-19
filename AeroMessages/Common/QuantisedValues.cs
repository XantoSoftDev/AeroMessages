using System.Numerics;
using System;
using Aero.Gen.Attributes;


namespace AeroMessages.Common
{
    /// <summary>
    /// One component of a rotation or aim vector, in the client's own 16-bit format:
    /// sign and magnitude, not two's complement and not biased. Bit 15 is the sign, bits
    /// 0..14 are the magnitude over [0, 1] scaled by 32767.
    ///
    /// Read out of FirefallClient.exe rather than guessed. Its dequantiser (the quaternion
    /// one at 0x00c97f40, the three-component one at 0x00c98650) computes, per component:
    ///
    ///     magnitude = (float)(raw &amp; 0x7fff) * (1.0f / 32767.0f)
    ///     result    = raw &amp; 0x8000 ? -magnitude : magnitude
    ///
    /// - the multiplier there is the literal 0x38000100, which is exactly 1/32767, and the
    /// sign is applied by OR-ing 0x80000000 into the float's bit pattern. Both PIN readings
    /// of this format were wrong: the original encode inverted every positive component,
    /// and treating the decode as 1 - v/32767 (which is what the code literally computed,
    /// so the "fix" matched it faithfully) is not what the client does either.
    /// </summary>
    [AeroBlock]
    public struct QuantisedFloat
    {
        private const float Scale = 32767.0f;
        private const ushort SignBit = 0x8000;
        private const ushort MagnitudeMask = 0x7fff;

        public ushort Value;

        public static implicit operator float(QuantisedFloat d)
        {
            float magnitude = (d.Value & MagnitudeMask) * (1.0f / Scale);

            return (d.Value & SignBit) != 0 ? -magnitude : magnitude;
        }

        public static implicit operator QuantisedFloat(float d)
        {
            // Out-of-range input would otherwise spill the magnitude into the sign bit and
            // come back as roughly the negation of itself.
            d = Math.Clamp(d, -1.0f, 1.0f);

            // 1.0 scales to 32767, which is the largest magnitude the 15 bits hold, so a
            // legal component can never collide with the sign.
            var magnitude = (ushort)MathF.Round(MathF.Abs(d) * Scale);

            return new QuantisedFloat { Value = d < 0.0f ? (ushort)(magnitude | SignBit) : magnitude };
        }

        public override string ToString() => $"{(float)this}";
    }
    
    [AeroBlock]
    public struct QuantisedVector2
    {
        public QuantisedFloat X;
        public QuantisedFloat Y;
        
        public static implicit operator Vector2(QuantisedVector2 d)
        {
            return new()
            {
                X = d.X,
                Y = d.Y
            };
        }

        public static implicit operator QuantisedVector2(Vector2 d)
        {
            return new()
            {
                X = d.X,
                Y = d.Y
            };
        }
    }
    
    [AeroBlock]
    public struct QuantisedVector3
    {
        public QuantisedFloat X;
        public QuantisedFloat Y;
        public QuantisedFloat Z;
        
        public static implicit operator Vector3(QuantisedVector3 d)
        {
            return new()
            {
                X = d.X,
                Y = d.Y,
                Z = d.Z
            };
        }

        public static implicit operator QuantisedVector3(Vector3 d)
        {
            return new()
            {
                X = d.X,
                Y = d.Y,
                Z = d.Z
            };
        }
    }
    
    [AeroBlock]
    public struct QuantisedVector4
    {
        public QuantisedFloat X;
        public QuantisedFloat Y;
        public QuantisedFloat Z;
        public QuantisedFloat W;
        
        public static implicit operator Vector4(QuantisedVector4 d)
        {
            return new()
            {
                X = d.X,
                Y = d.Y,
                Z = d.Z,
                W = d.W
            };
        }

        public static implicit operator QuantisedVector4(Vector4 d)
        {
            return new()
            {
                X = d.X,
                Y = d.Y,
                Z = d.Z,
                W = d.W
            };
        }
    }
    
    [AeroBlock]
    public struct QuantisedQuaternion
    {
        public QuantisedFloat X;
        public QuantisedFloat Y;
        public QuantisedFloat Z;
        public QuantisedFloat W;
        
        public static implicit operator Quaternion(QuantisedQuaternion d)
        {
            return new()
            {
                X = d.X,
                Y = d.Y,
                Z = d.Z,
                W = d.W
            };
        }

        public static implicit operator QuantisedQuaternion(Quaternion d)
        {
            return new()
            {
                X = d.X,
                Y = d.Y,
                Z = d.Z,
                W = d.W
            };
        }
    }
}