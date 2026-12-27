# 🔐 Cipher36

**A pencil-and-paper cipher for letters and digits,** with software to help: an encryptor in C# and a
key-pad generator in F#.

Classic hand ciphers cover 26 letters. Cipher36 uses all 36 characters of `A–Z0–9`, so numbers,
abbreviations and code words go through without spelling them out.

> [!CAUTION]
> This is a project for learning and fun. Do not protect real secrets with it; use
> [age](https://github.com/FiloSottile/age) or GnuPG for that.

## The idea

Number the characters `A = 0 … Z = 25, 0 = 26 … 9 = 35`. Each ciphertext character is the key minus the
plaintext:

$$
C = (K - P) \bmod 36 \qquad\Longleftrightarrow\qquad P = (K - C) \bmod 36
$$

Both directions are the same operation, so there is only **one** table and one procedure to learn.
This is the Beaufort cipher, extended to 36 characters.

By hand: find the key character in the left column of the *tabula recta* and the message character in
the header row. The ciphertext is where they meet. To decrypt, do the same with the ciphertext.

The full table, and the conventions for punctuation, numbers and code names, are in
[`docs/Cipher36.md`](docs/Cipher36.md) (in Latin).

## Encryptor

```bash
cd Encryptor
dotnet run -- KEY HELLOWORLD        # DAN60Z77LL
dotnet run -- -d KEY DAN60Z77LL     # HELLOWORLD
```

Use only `A–Z` and `0–9`; lowercase is converted, but spaces and accents are not supported.

| Option | Default | Effect |
| --- | --- | --- |
| `-a`, `--autokey` | true | After the password, continue the key with the message itself |
| `-d`, `--decrypt` | false | Decrypt; needed only with autokey |
| `-v`, `--verbose` | false | Also print the key stream and the text |

**Why autokey?** A short repeated password leaves a pattern that is easy to attack. With autokey the
password only starts the key stream:

```text
Key      K E Y H E L L O W O
Message  H E L L O W O R L D
Cipher   D A N 6 0 Z 7 7 L L
```

To repeat the password instead, use `-a false`: the same input then gives `DAN90C6XNH`.

## Generator

Prints numbered pages of random-looking characters in groups of five, ready to be used as key pads.
Arguments: a hexadecimal starting value, and the number of characters.

```bash
cd Generator
dotnet run -- 4550718382 50
```

```text
----
P000
----
QYJOW NIVEQ DTZAK M68MC 7AYXJ
Z50CX A5ST9 A2166 NPFOZ IHKI0
```

It works with a 4096-bit linear feedback shift register whose output is thinned by self-shrinking:
bits are taken in pairs, and the first bit of the pair decides whether the second is kept.

```mermaid
flowchart LR
    S[Starting value] --> L[4096-bit GLFSR<br/>x⁴⁰⁹⁶ + x²⁷ + x¹⁵ + x + 1]
    L --> K{First bit<br/>of the pair?}
    K -->|1| T[Keep the second bit]
    K -->|0| X[Drop the pair]
    T --> B[Convert to base 36] --> P[Pages of 125 characters]
```

The pages are fully determined by the starting value, so this is **not** a true one-time pad: whoever
knows or guesses that value can print the same pages.

## Building

The projects target .NET 6, which is out of support. They build and run with a newer SDK if you allow
it to use a newer runtime:

```bash
export DOTNET_ROLL_FORWARD=Major
```

## License

[BSD 3-Clause](LICENSE)
