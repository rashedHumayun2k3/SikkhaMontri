namespace SikkhaMontri.BuildingBlocks.Errors;

/// <summary>Translated problem titles (Accept-Language: bn | en). The app switches on <c>code</c>, the title is for display.</summary>
public static class ProblemTitles
{
    private static readonly Dictionary<string, (string Bn, string En)> Titles = new()
    {
        [ErrorCodes.ValidationFailed] = ("তথ্যগুলো আবার দেখো", "Please check the details"),
        [ErrorCodes.TokenExpired] = ("সেশনের মেয়াদ শেষ", "Session expired"),
        [ErrorCodes.Unauthenticated] = ("আবার লগইন করো", "Please sign in"),
        [ErrorCodes.InsufficientCredits] = ("ক্রেডিট যথেষ্ট নয়", "Not enough credits"),
        [ErrorCodes.PremiumRequired] = ("প্রিমিয়াম প্রয়োজন", "Premium required"),
        [ErrorCodes.NotUnlocked] = ("এখনো খোলেনি", "Not unlocked yet"),
        [ErrorCodes.Forbidden] = ("অনুমতি নেই", "Not allowed"),
        [ErrorCodes.NotFound] = ("খুঁজে পাওয়া যায়নি", "Not found"),
        [ErrorCodes.AttemptClosed] = ("পরীক্ষার সময় শেষ", "The attempt is closed"),
        [ErrorCodes.DuplicateRequest] = ("একই অনুরোধ আগে এসেছে", "Duplicate request"),
        [ErrorCodes.Conflict] = ("অন্য কেউ আগেই বদলেছে", "Changed by someone else"),
        [ErrorCodes.UpdateRequired] = ("অ্যাপ আপডেট করো", "Please update the app"),
        [ErrorCodes.LimitReached] = ("আজকের ফ্রি সীমা শেষ", "Today's free limit is used"),
        [ErrorCodes.RateLimited] = ("একটু পরে চেষ্টা করো", "Too many requests"),
        [ErrorCodes.Maintenance] = ("রক্ষণাবেক্ষণ চলছে", "Under maintenance"),
        [ErrorCodes.InternalError] = ("কিছু একটা ভুল হয়েছে", "Something went wrong"),
        [ErrorCodes.OtpInvalid] = ("কোডটি সঠিক নয়", "The code is not correct"),
        [ErrorCodes.OtpExpired] = ("কোডের মেয়াদ শেষ", "The code has expired"),
        [ErrorCodes.AccountBlocked] = ("অ্যাকাউন্ট বন্ধ আছে", "This account is blocked"),
        [ErrorCodes.FileTypeNotAllowed] = ("এই ধরনের ফাইল চলবে না", "This file type is not allowed"),
        [ErrorCodes.FileTooLarge] = ("ফাইলটি অনেক বড়", "The file is too large"),
        [ErrorCodes.FileNotReady] = ("ফাইল এখনো তৈরি হয়নি", "The file is not ready yet"),
        [ErrorCodes.FileRejected] = ("ফাইলটি গ্রহণ করা যায়নি", "The file was rejected"),
    };

    public static string For(string code, string language) =>
        Titles.TryGetValue(code, out var t) ? (language == "en" ? t.En : t.Bn) : code;
}
