using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace TwoKnightsGame.Figures
{
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
    [JsonDerivedType(typeof(Knight), "knight")]
    public interface IFigure
    {
        public int X { get; set; }
        public int Y { get; set; }
        
        public bool TryMove(int x, int y);
    }
}
