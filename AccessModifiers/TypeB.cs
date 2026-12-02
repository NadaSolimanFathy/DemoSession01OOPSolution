namespace AccessModifiers
{
    internal class TypeB : TypeA
    {


        public TypeB()/*:base() -  With Inheritance  */
        {
            //privateField=10; //Invalid : Private
            internalField=10;  //Valid 
            publicField=10;    //Valid 
            /*private*/
            protectedField=10; //Valid   Act As  Private   For Child (Inside , OutSide)
            internalProtectedField=10;//Valid   Act As  Internal
            privateProtectedField=10;//Valid Act As Private
        }


        public void TestTypeAWithoutInheritance()
        {
            TypeA typeA = new TypeA();
            //Console.WriteLine(typeA.privateField);//Invalid : Private 
            Console.WriteLine(typeA.internalField);//Valid : Internal --> AccessModifiers Project
            Console.WriteLine(typeA.publicField); //Valid : Public --> AccessModifiers Project + Reference Project
            //Console.WriteLine(typeA.protectedField);//Invalid behave like private 
            Console.WriteLine(typeA.internalProtectedField);//Valid : Internal --> AccessModifiers Project
            //Console.WriteLine(typeA.privateProtectedField);//Invalid behave like private 

        }
    }
}
