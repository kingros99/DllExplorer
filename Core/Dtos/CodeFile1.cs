namespace Core.Dtos
{
    public enum enAccessModifier
    {
        Public,
        Private,
        Protected,
        Internal,
        ProtectedInternal,
        PrivateProtected // Reflection: method.IsFamilyAndAssembly

    }
    [Flags]
    public enum enMemberModifiers
    {
        None = 0,
        Static = 1,
        ReadOnly = 2,
        Const = 4,
        Abstract = 8,
        Virtual = 16,
        Sealed = 32
    }

}