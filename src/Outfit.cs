namespace WuppyGuard;
internal sealed partial class Art {
    void Dress(){
        string wool=night?"#f6f1df":"#485784";
        string bow=night?"#423139":"#283453";
        string dress=night?"""
            <path fill="#f1dda0" d="M-30 -35L-43 11Q0 29 43 12L26 -38Z"/>
            <path fill="#b5985f" stroke="none" d="M-29 -21L-37 10L-17 14L-10 -18L12 17L23 14L12 -24Z"/>
            <path fill="#fff9e3" d="M-42 5Q-54 15 -42 19Q-40 28 -28 23Q-21 32 -11 24Q1 35 11 26Q25 32 31 24Q54 27 44 9Q2 23 -42 5Z"/>
            <path d="M-25 -54Q-4 -68 23 -55L37 -6L21 0L6 -35L-8 -3L-36 -6Z" fill="#44373a"/>
            <path fill="#fafff9" d="M-24 -58Q-38 -48 -21 -45Q-19 -35 -9 -39L4 -35L25 -45Q37 -57 19 -59L3 -46Z"/>
            <path d="M-12 -54L4 -47L17 -55L14 -39L3 -45L-9 -38Z" fill="#202734"/>
            <path d="M-38 8L-26 11L16 11L38 6" stroke="#a66033" stroke-width="3" fill="none"/>
            <circle cx="-15" cy="11" r="5" fill="url(#gold)"/><circle cx="17" cy="11" r="5" fill="url(#gold)"/>
            """ : """
            <path fill="url(#coat)" d="M-24 -51Q-9 -69 20 -55L28 -26L43 13Q4 24 -46 15L-27 -24Z"/>
            <path fill="#202439" stroke="none" d="M-8 -45L-14 14L-29 8L-20 -15L-36 3L-21 -48Z"/>
            <path fill="#4b5e8f" d="M-23 -47L-44 7L-12 13L1 -42Z"/>
            <path d="M-18 -52Q-17 -34 9 -36L27 -44L21 -57Z" fill="url(#gold)"/>
            <circle cx="6" cy="-48" r="8" fill="#333348"/><path d="M6 -53L9 -48L6 -43L3 -48Z" fill="#ffdf67" stroke="none"/>
            <path d="M9 -32L10 5M1 -31L-4 -13M18 -34L26 -8" stroke="#f7ce54" stroke-width="2"/>
            """+At(-31,6,Flower,.87)+At(-10,8,Flower,.58)+At(33,4,Flower,.55);
        Part("coat",60,72,dress);
        Part("arm",26,51,$"""
            <path fill="{(night?"#43373d":"url(#skin)")}" d="M-11 -1Q0 -18 10 -1L12 32Q2 43 -11 34Z"/>
            <path d="M-11 8L10 6L11 12L-11 14Z" fill="{bow}"/>
            """);
        Part("glove",27,47,$"""
            <path d="M-10 -5Q1 -14 10 -5L11 29L-12 30Z" fill="{(night?"#423538":"#333c58")}"/>
            <path fill="url(#skin)" d="M-9 25Q-8 39 3 38L11 33L12 25L4 19Z"/>
            <path fill="{wool}" d="M-13 10Q-22 16 -15 25L-12 31Q-5 36 1 29Q20 35 16 12Z"/>
            <circle cx="-3" cy="20" r="5" fill="url(#gold)"/>
            """);
        Part("thigh",18,54,$"""
            <path fill="url(#skin)" d="M-13 -6L13 -6L10 43Q1 52 -10 42Z"/>
            <path d="M-11 15L12 13L11 19L-11 21Z" fill="{(night?"#d6b75b":"#313452")}"/>
            """);
        Part("boot",32,52,$"""
            <path d="M-10 0L11 0L10 28L22 33Q30 41 22 45L-11 44Z" fill="{(night?"#7c4a38":"#2c3550")}"/>
            <path d="M-10 21L7 20L10 30L-8 28Z" stroke="none" fill="{(night?"#ad7450":"#49587d")}"/>
            <path d="M-10 42L22 43" stroke-width="5"/>
            <path d="M-14 1Q-5 -10 13 -4L16 12L-15 16Z" fill="{(night?"#925937":"#444965")}"/>
            """+(night?"""<path d="M-10 7L6 4" stroke="#e5b679" stroke-width="3"/>""":At(1,6,Flower,.66)));
    }
    void Gear(){
        Part("stump",66,40,"""
            <path d="M-53 -15Q-51 8 -60 24Q-46 32 -31 27Q-4 40 25 29Q48 32 59 21Q49 6 53 -15Z" fill="#584432"/>
            <path d="M-47 -8Q-41 5 -49 20M-30 -5Q-22 12 -28 24M4 -6Q-1 10 2 25M35 -8Q31 7 39 22" stroke="#382c27" stroke-width="5" fill="none"/>
            <path d="M-36 1L-37 16M17 -3Q11 11 16 23" stroke="#92724a" stroke-width="3" fill="none"/>
            <ellipse cy="-15" rx="55" ry="16" fill="#a88353"/>
            <ellipse cy="-15" rx="42" ry="10" fill="none" stroke="#7a5b3d"/>
            <path d="M-22 -14Q4 -27 23 -15Q28 -7 0 -10Q-16 -12 -3 -15M32 -19L52 -22" fill="none" stroke="#755237"/>
            """);
        string petal="""
            <path d="M-10 -2Q-19 -31 -41 -48Q-50 -66 -32 -79Q-14 -92 0 -78Q15 -91 32 -79Q56 -60 36 -41Q11 -21 11 -3Z" fill="url(#steel)" stroke-width="4"/>
            <path d="M-33 -66Q-16 -80 0 -65Q16 -79 31 -64Q42 -51 18 -32L0 -6L-17 -28Z" fill="#25293d"/>
            <path d="M0 -9Q-7 -38 -25 -47C-34 -59 -12 -68 0 -53C11 -69 34 -59 23 -44Q5 -26 0 -9Z" fill="#4a5c83"/>
            <path d="M0 -53L0 -17M-18 -51L-5 -33M17 -51L6 -34" fill="none" stroke="#8497b5" stroke-width="2"/>
            <path d="M-37 -70L-27 -63L-34 -54L-42 -61Z" fill="url(#gold)"/>
            <path d="M8 -77Q22 -87 35 -70" fill="none" stroke="#eee6cf" stroke-width="2"/>
            """;
        string petals=string.Concat(Enumerable.Range(0,4).Select(i=>$"<g transform='rotate({45+90*i})'>{petal}</g>"));
        Part("shield",100,100,petals+"""
            <path d="M-14 -7L0 -31L13 -7L28 0L13 7L0 30L-13 7L-28 0Z" fill="#323747"/>
            <path d="M0 -23L5 -5L19 0L5 5L0 23L-5 5L-19 0L-5 -5Z" fill="url(#gold)"/>
            <circle r="7" fill="#fff6ba"/>
            """);
        Part("drop",16,23,"""<path d="M0 -18Q22 12 0 18Q-22 12 0 -18Z" fill="#5addff"/><ellipse cx="-4" cy="6" rx="2.6" ry="5" fill="white" stroke="none"/>""");
        Part("star",24,24,"""<path d="M0 -23L5 -6L22 0L5 5L0 23L-5 5L-22 0L-5 -6Z" fill="#fffde4" stroke="#ffdb62"/>""");
        Part("shadow",95,20,"""<ellipse rx="90" ry="14" fill="#100e21" stroke="none" opacity=".54"/>""");
        Part("zzz",25,26,"""<path fill="#f8f2bb" d="M-19 -14L12 -21L16 -14L0 9L20 5L22 14L-13 21L-16 14L1 -9L-17 -5Z"/>""");
    }
}
