namespace AccessModifiers
{
    internal class Test
    {
        public void Testing()
        {
            TypeB typeB = new TypeB();
            //typeB.privateField=10; //Invalid : Private From Type A (Valid Only Inside Type A Scope)
            typeB.internalField=10;  //Valid  AccessModifiers
            typeB.publicField=10;    //Valid 
            //typeB.protectedField=10; //Valid   Act As  Private   For Child (Inside , OutSide)
            typeB.internalProtectedField=10;//Valid   Act As  Internal
            //typeB.privateProtectedField=10;//Valid Act As Private
        }
    }
}
