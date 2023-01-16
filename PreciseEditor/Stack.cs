using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace PreciseEditor
{
    internal enum RECTYPE { pos, rot, deltaPos, deltaRot, quaternion };
    internal class StackRec
    {
        internal RECTYPE type;
        internal Vector3 vector;
        internal Quaternion quat;

        internal float delta;

        internal StackRec(RECTYPE rec, Vector3 vector)
        {
            this.type = rec;
            this.vector= vector;
        }

        internal StackRec(RECTYPE rec, float delta)
        {
            this.type = rec;
            this.delta = delta;
        }
        internal StackRec(RECTYPE rec, Quaternion   quat)
        {
            this.type = rec;
            this.quat = quat;
        }
    }
}
