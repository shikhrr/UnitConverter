using System;
using System.Drawing;
using Grasshopper;
using Grasshopper.Kernel;

namespace UnitConverter
{
    public class UnitConverterInfo : GH_AssemblyInfo
    {
        public override string Name => "UnitConverter";

        //Return a 24x24 pixel bitmap to represent this GHA library.
        public override Bitmap Icon => null;

        //Return a short string describing the purpose of this GHA library.
        public override string Description => "";

        public override Guid Id => new Guid("d580443e-5b18-43fe-83dc-ab200391a42f");

        //Return a string identifying you or your company.
        public override string AuthorName => "";

        //Return a string representing your preferred contact details.
        public override string AuthorContact => "";
    }
}