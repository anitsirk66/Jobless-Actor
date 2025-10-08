using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace bezraboten_aktior
{
    public class Filming
    {
        public int Start {  get; set; }
        public int End {  get; set; }

        public int TimePeriod => End - Start;
        public Filming(int start, int end) 
        {
            this.Start = start;
            this.End = end;
        }

    }
}
