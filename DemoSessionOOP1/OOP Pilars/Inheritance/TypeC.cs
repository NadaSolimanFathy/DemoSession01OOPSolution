using AccessModifiers;

namespace DemoSessionOOP1
{
    public class TypeC : TypeA
    {

        public int Password { get; set; }

        public TypeC()/*:base() -  With Inheritance  */
        {
            //privateField=10; //Invalid : Private For Type A
            //internalField=10;  //Valid  //For Access Modifier   Project
            publicField=10;    //Valid 
            protectedField=10; //Valid   Act As  Private   For Child (Inside , OutSide)
            /**private */
            internalProtectedField=10;//Valid   Act As  Private Outside Scope 
            //privateProtectedField=10;//InValid
        }

    }
    public class TypeD : TypeC
    {
        public TypeD()
        {
            //privateField=10; //Invalid : Private For Type A
            //internalField=10;  //Valid  //For Access Modifier   Project
            publicField=10;    //Valid 
            protectedField=10; //Valid   Act As  Private   For Child (Inside , OutSide)
            /**private */
            internalProtectedField=10;//Valid   Act As  Private
            //privateProtectedField=10;//InValid
        }
    }
}
