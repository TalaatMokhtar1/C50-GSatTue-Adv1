namespace Assignment10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1

            // Q1: What is a generic class? Why use generics?

            // - هو كلاس بيتعرف ب Type Parameter (زي T) بدل ما نثبت نوع بيانات واحد،
            //   ولما نعمل منه object بنحدد النوع الحقيقي (زي Container<int>
            //
            // ليه بنستخدم ال Generics؟
            // 1- Code Reusability (إعادة استخدام الكود): بنكتب الكلاس أو الميثود مرة واحدة بس وتشتغل مع أي نوع بيانات من غير تكرار.
            // 2- Type Safety (أمان الأنواع): ال Compiler بيكتشف أخطاء الأنواع وقت ال Compile Time بدل ما يحصل Run-time Error زي ما بيحصل مع object.
            // 3- Better Performance (أداء أحسن): بنمنع ال Boxing وال Unboxing اللي بتحصل مع ال Value Types لما نتعامل ب object.
            #endregion
        }
    }
}
