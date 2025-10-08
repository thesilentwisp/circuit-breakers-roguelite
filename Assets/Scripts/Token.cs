using System;
using System.Collections.Generic;

public enum Token { En, R, B, G, W, Any } //Energy, Red, Blue, Green, Wild, Any

[Serializable]
public struct TokenStack
{
    public Token token;
    public int amount;
}
public static class TokenExt
{
    public static string Short(this Token t) => t switch
    {
        Token.En => "⚡",
        Token.R => "🔺",
        Token.B => "🛡️",
        Token.G => "✳️",
        Token.W => "🌈",
        Token.Any => "∗",
        _ => ">"
    };
}
