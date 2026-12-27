using System.CommandLine;

var passwordArgument = new Argument<string>("password") { Description = "The password.", DefaultValueFactory = _ => "" };
var textArgument = new Argument<string>("text") { Description = "The plain text or encrypted text.", DefaultValueFactory = _ => "" };
var verboseOption = new Option<bool>("--verbose", "-v") { Description = "Verbose: print key and text." };
var decryptOption = new Option<bool>("--decrypt", "-d") { Description = "Decrypt the text, only makes sense if autokey = true." };
var autokeyOption = new Option<bool>("--autokey", "-a") { Description = "Use autokey algorithm.", DefaultValueFactory = _ => true };

var cmd = new RootCommand("Text encryptor application.")
{
    passwordArgument, textArgument, autokeyOption, decryptOption, verboseOption,
};

cmd.SetAction(result => Console.WriteLine(Encryptor.Encrypt(
    result.GetRequiredValue(passwordArgument),
    result.GetRequiredValue(textArgument),
    result.GetValue(autokeyOption),
    result.GetValue(decryptOption),
    result.GetValue(verboseOption))));

return cmd.Parse(args).Invoke();
