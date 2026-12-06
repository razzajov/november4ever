"""Second take on the base faces: grounded appeal (real-world attractive, never glamour or advert).
Usage: python appeal.py   -> StyleTest~/bases/<Name>2_B_painterly_s*.png"""
import portraits as P
P.CHARACTERS = {
    "Tyler2": ("a 19 year old fry cook from a small American rust-belt town: lean lanky young man with a naturally good-looking, "
               "likeable boyish face, clear skin, strong brows, warm dark brown eyes, a little tired, short messy brown hair, "
               "faint stubble, wearing a faded olive-grey zip-up hoodie over a dark t-shirt"),
    # Written look (locals/tyler-and-elena.md, writing thread): quietly beautiful, severe resting face.
    "Elena3": ("a 27 year old library assistant from a small American rust-belt town: slim woman, quietly beautiful in an "
               "unshowy bookish way, fine features, clear pale skin, striking grey eyes, a severe composed resting face, "
               "very dark brown almost black hair twisted up into a bun at the back of her head and pinned in place with a yellow pencil "
               "stuck through it, a loose strand at the temple, thin dark-framed glasses pushed up on top of her head resting in her hair, "
               "nothing on her eyes, no makeup, "
               "wearing a muted rust-brown knitted button cardigan over a pale cream collared blouse"),
}
P.STYLES = {"B_painterly": P.STYLES["B_painterly"].replace("sombre mood", "quiet mood, healthy natural skin tones")}
P.FRAMING = P.FRAMING.replace("neutral tired expression", "calm neutral expression")
P.bases(seeds=(31, 32, 33))
