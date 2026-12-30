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

            #region Question 2
            // Q2: Write a generic class Container<T> with Add and Get methods.

            Console.WriteLine("=== Question 2: Container<T> ===");
            Container<int> intContainer = new Container<int>();
            intContainer.Add(10);
            intContainer.Add(20);
            Console.WriteLine($"Int Container [0]: {intContainer.Get(0)}");

            Container<string> stringContainer = new Container<string>();
            stringContainer.Add("Clean Code");
            Console.WriteLine($"String Container [0]: {stringContainer.Get(0)}");
            Console.WriteLine();
            #endregion
        }
    }
}
