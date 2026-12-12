"""Photo reference faces for three new women (Megan, Kayla, Gina), AI-made, no real person.
Same flow as photo_ref.py, with its own lock name so it takes turns with the other threads.

  python new_women.py refs <id> [seeds...]
  python new_women.py repaint <id> <ref_seed> [seeds...]
"""
import sys
sys.path.insert(0, r"D:\Projects\November-Forever\Tools\Portraits")
import photo_ref as R
R.P.ME = "new women thread"

R.REFS.update({
    "megan": ("a strikingly beautiful 30 year old American primary school teacher, like a young actress in an indie film, warm and bright, a grown woman with an adult face, "
              "smooth luminous skin, flattering soft light: a long oval face with a high forehead, very fair skin with dense ginger freckles across "
              "her nose, cheeks and forehead, wide-set bright green eyes with a bright catchlight, pale ginger lashes and soft "
              "pale ginger eyebrows, a long straight narrow nose, a wide mouth with a thin upper lip and a fuller lower lip, no makeup, "
              "thick wavy natural copper-red hair to the shoulders, half tied back with loose strands at her temples, tiny gold stud "
              "earrings, wearing a mustard-yellow chunky knit cardigan over a white collared blouse under an open navy duffle coat"),
    "kayla": ("a very cute, strikingly pretty 23 year old American bank teller, like a young actress in an indie film, playful and quick, a grown woman with an adult face, smooth luminous skin: "
              "a short soft face with a softly squared jaw and rosy cheeks, large round light blue eyes with a thick black winged "
              "eyeliner flick, thick straight dark brown eyebrows darker than her hair, a short upturned button nose with a tiny silver "
              "nose stud, a small full pouty mouth with glossy pink lip balm, a small beauty mark just above the right corner of her upper lip, "
              "caramel-brown hair with lighter honey-blonde ends in a choppy layered shoulder-length shag with feathered ends flicking out and long curtain bangs parted in the middle, several small "
              "silver hoops up one ear, wearing a pale pink puffer jacket open over a navy blazer and a white blouse"),
    "gina": ("a strikingly beautiful 38 year old Italian-American woman, like an actress in an indie film, earthy, wry and self-possessed, youthful for her age, smooth glowing skin with only faint lines: "
             "a long face with a strong jaw and a long neck, pale olive skin, heavy dark arched eyebrows, deep-set dark brown eyes "
             "with a bright catchlight and faint smile lines at the corners, a strong Roman nose with a small bump, a wide full mouth "
             "with muted berry-coloured lipstick, big loose very curly dark brown hair to the shoulders with a few silver strands at "
             "one temple, small silver hoop earrings, looking about 38, wearing a worn black leather jacket over a "
             "charcoal roll-neck sweater"),
})
R.KEEP.update({
    "megan": "the copper-red wavy hair, the dense freckles, the bright green eyes, the long oval face",
    "kayla": "the caramel shag with curtain bangs, the winged eyeliner, the nose stud, the beauty mark, the round light blue eyes",
    "gina": "the big dark curls with silver strands, the Roman nose, the heavy dark brows, the berry lipstick, the smile lines",
})

if __name__ == "__main__":
    cmd, lid = sys.argv[1], sys.argv[2]
    if cmd == "refs":
        R.refs(lid, [int(a) for a in sys.argv[3:]])
    elif cmd == "repaint":
        R.repaint(lid, sys.argv[3], [int(a) for a in sys.argv[4:]])
