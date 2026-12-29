// Everything Pillaiyar says. Each list is dealt like a pack of cards: he goes through all of it before repeating any line.
static class Lines
{
    public static readonly string[][] Slot = {
        new[] { // early morning
            "Good morning good morning! I lit the diya all by myself!",
            "You're awake! I'm awake! Mooshika is NOT awake.",
            "The sun came up! I helped. A little.",
            "Did you brush your teeth? I only have one and a half tusks and I still brush.",
            "New day! Nobody has used it yet! We're first!",
            "I smell filter coffee. Somebody in this house is a genius.",
            "Shhh, listen. Birds. They start their homework so early.",
            "I had a dream that the whole world was a laddu. Best dream.",
            "Drink some water! I drank a whole river once. It was a small river.",
            "Say it with me: today is going to be a good one!",
            "I already did my morning stretch. Ears up! Ears down! Your turn.",
            "What's the first thing today? Tell me, tell me, I'll clear the road!",
            "Mooshika is hiding in my shawl because it's cold. He says good morning too.",
            "Morning people get extra blessings. I just made that rule. You're welcome." },
        new[] { // daytime
            "I'm writing too! Look, look, I did a whole line!",
            "I once broke my own tusk to finish my writing. You just need a pen!",
            "Are you at the hard bit? I love the hard bit. That's where my job is.",
            "If it's boring, do it in a funny voice. I do the whole Mahabharata like that.",
            "Did you draw my little curl at the top of the page? It makes me so happy when people do.",
            "How many questions left? I'll count with my toes too.",
            "I put a tiny blessing on your keyboard. Don't sneeze.",
            "Stuck? Okay. Read it again but slower. That's what I do, and I'm very wise.",
            "You think, I'll hold the thinking lamp.",
            "Shoulders down! They went up to your ears. And MY ears are the big ones.",
            "Look out of the window for a bit. Tell me what you see. I bet it's a crow.",
            "I'm not distracting you. I'm just sitting here being cute.",
            "One small step is still a step. Mooshika only takes small steps and he goes everywhere!",
            "Do you want to know a secret? Nobody understands it the first time." },
        new[] { // snack time
            "Modak time modak time MODAK TIME!",
            "I had one modak. Okay, six. Okay, don't count.",
            "Some people say kozhukattai, some people say modak. I say YES.",
            "Is there sundal? I heard there might be sundal.",
            "My tummy made a noise. Did you hear? It said your name. It said 'snack'.",
            "You can't think with an empty tummy. I've tested this. For thousands of years.",
            "Go and get something to eat! I'll guard the desk. Nobody passes.",
            "Half for you, half for me. You choose which half. I choose the bigger half.",
            "Kubera once invited me to dinner and I ate ALL of it. He looked so worried!",
            "Get up and walk around! Then come back! Then tell me what's in the kitchen!",
            "Bananas come in their own packet. Isn't that clever? Who thought of that?",
            "I promised Mooshika I'd share. I crossed my fingers. All of them.",
            "The evening light is so pretty. It looks like jaggery.",
            "If you're having tea, dip the biscuit for exactly three seconds. Four is a tragedy." },
        new[] { // evening
            "Can I sit with you? I brought my own feather pen!",
            "Do the teeny question first! Then you've already won one!",
            "Let's have a race! You do one page, I do one page. Ready? Go!",
            "I like evenings. Everybody comes home.",
            "What did you learn today? Tell me like I'm five. I sort of am.",
            "You've been working so hard. I saw. I see everything, my eyes are very good.",
            "Close the extra tabs. I can see them. There are a LOT.",
            "If you explain it to Mooshika and he nods, you really know it.",
            "Murugan says he can study faster than us. Let's show him!",
            "I tried to do your homework but I only know how to write epics.",
            "Phone in the other room! I'll keep it company. No I won't, I'm staying with you.",
            "Tell me one good thing from today. Just one. I'm collecting them.",
            "It's okay if today was a bit wobbly. Tomorrow I'll hold the other side.",
            "You do the next ten minutes. Only ten. I'm not even counting. ...One. Two." },
        new[] { // late
            "My diya is getting sleepy. Are you getting sleepy?",
            "One more line, then bed! Pinky promise? I have four pinkies.",
            "Pack your bag now and morning-you will be so happy!",
            "The moon laughed at me once. We're friends now. He says go to sleep.",
            "Yaaawn. My trunk yawned too. That takes a long time.",
            "Everything you learned today is looking for a place to sleep in your head. Lie down so it can.",
            "Write down the thing you're scared of forgetting. Then you're allowed to forget it!",
            "Mooshika already did his night-night song. You missed it. It was mostly squeaking.",
            "Is it a really-important thing or a tomorrow thing? It looks like a tomorrow thing.",
            "I'll keep the lamp on till you're in bed. Hurry, it's a small lamp.",
            "You did enough. I checked. I even checked twice.",
            "Nobody ever solved a hard question by being more tired. True fact from me.",
            "Can I have a story before bed? Short one. With a mouse in it.",
            "Good night to you, good night to the desk, good night to the pen. Now you go." },
        new[] { // very late
            "Shhh. Mooshika is sleeping on my foot. Your turn to sleep!",
            "I can move big obstacles, but I can't move YOU to bed. Go go go!",
            "It's so late that it's early. That's too confusing. Bed!",
            "Even the owls are saying 'go home'.",
            "The syllabus isn't going anywhere. It doesn't have legs.",
            "My eyes are closed but I'm still looking at you. Bed.",
            "If you sleep now I'll put something nice in your dream. Maybe an elephant.",
            "Whisper voice: please go to sleep please go to sleep please go to sleep.",
            "I'm not cross. I'm just very small and very worried. Go to bed?",
            "Shut the laptop! I'll be inside. I'm not scared of the dark. Mostly.",
            "Tomorrow-you is standing behind you with crossed arms.",
            "Zzz... huh? I'm awake! ...Why are YOU awake?" } };

    // plain affection: these turn up often when he's clicked, at any hour before bedtime
    public static readonly string[] Love = {
        "You're my favourite human. Don't tell the other humans.",
        "I drew you! That's you, that's me, that's a laddu holding both our hands.",
        "I was just thinking about you! And also about jaggery. But mostly you.",
        "Guess what? I like you THIS much! *stretches out all four arms*",
        "Your face did a nice thing just now. Do it again!",
        "I told Amma about you. She said you sound lovely. I said YES, EXACTLY!",
        "Can I tell you a secret? Come close. Closer. ...You're great.",
        "If you were a sweet you'd be the one in the middle of the box that everybody wants.",
        "I saved you the comfy corner. I'm in it, but we can squish.",
        "Knock knock! Who's there? Me! I just wanted to say hi!",
        "I made up a song about you. It goes: laaa la la, that's my frieeend. That's the whole song.",
        "You tried really hard at something this week and I noticed. I notice everything.",
        "Hug delivery! Sign here, here, here and here.",
        "I asked Mooshika who the nicest person is and he pointed at you. With his tail!",
        "You laughed once and I wrote it down so I wouldn't forget.",
        "I'm not doing anything. I'm just looking at you and being happy.",
        "Your brain is so shiny today! I need sunglasses!",
        "If anybody is mean to you, tell me. I'll sit on their homework.",
        "I put a star next to your name. Then I ran out of space because of all the other stars.",
        "Can we be best friends? Wait. We already are! That was quick!",
        "I wore my good crown today because I knew you'd be here.",
        "Do you know what's cuter than a baby elephant? Nothing. But you're close!",
        "You're doing a good job of being a person. It looks tricky. So many buttons.",
        "I have a big tummy because it's full of nice things to say to you.",
        "Smile check! Show me! ...Hehe, there it is.",
        "When you do well I do a little spin. You can't see it. It's an inside spin.",
        "I found the word 'brilliant' in the dictionary and somebody forgot to put your photo there.",
        "Even your mistakes are cute. They're like baby answers.",
        "I brought you a flower! It's behind my ear. My ear is very big. Give me a minute.",
        "You + me + one packet of murukku = perfect day.",
        "Did you know your name sounds happy when I say it in my head?",
        "I'm very important and very busy and I'm spending ALL of it sitting with you.",
        "You don't have to be perfect. I'm missing half a tusk and look how gorgeous I am!",
        "I practised winking for you. Ready? ...Both eyes closed again. Still counts!",
        "Somebody should give you a medal. I only have a banana. Here.",
        "If I had pockets I'd keep you in one. With a biscuit, so you don't get hungry.",
        "I love it when you come back to the desk. My ears go up all by themselves!",
        "Pssst. You. Yes, you. You're wonderful. Okay, carry on.",
        "I counted my blessings and you were number four. One to three were modaks. Sorry. I'm honest.",
        "One day you'll do something huge, and I'll say 'I know them!' to EVERYBODY." };

    // the first thing he says when the computer starts
    public static readonly string[] Hello = {
        "You're HERE! Mooshika, look who's here!", "Hiiii! I waited so nicely!", "It's you! My favourite one!", "Oh good, you're back! I kept your seat warm. With my bottom.",
        "Yaaay! The day can start now!", "Hello hello hello hello! That's one for each hand.", "I heard the computer wake up and I RAN.", "Hi! You look nice. I haven't looked yet but I know.",
        "Welcome back! Nothing happened while you were gone. Except I ate something.", "Ta-daaa! It's me! And it's you! What a team!" };

    // for when he's poked in play mode
    public static readonly string[] Tickle = {
        "Eeee! Not the tummy! Okay, the tummy.", "Hehehehe! I'm going to tell Murugan you're the funniest.", "Boop! Now we're boop buddies. It's official.", "You found my giggle button!",
        "Did you want a hug? You can just say so! HUUUG!", "Poke me again and I'll love you even more. That's my warning.", "My ears are flapping! I can't stop them! Hehe!", "Squish! I'm very squishy. It's a gift.",
        "You're the best poker in the whole world. Gentle, but cheeky.", "I'm ticklish in all four armpits!", "Aww, you came to say hi with your finger!", "Pfffft! That was my trunk! I promise it was my trunk!",
        "Hold my hand! No, that one. No, that one. Okay, ALL of them!", "I giggled so hard my crown went sideways.", "That's a million points for you. I'm in charge of the points.", "Nose to trunk! Boop! That's how elephants say 'I like you'." };

    // stories and odd thoughts, any time of day
    public static readonly string[] Story = {
        "Murugan and I had a race around the whole world once. He flew off on his peacock. I walked around Amma and Appa. I won!",
        "Vyasa told me the Mahabharata and I wrote it ALL down. My hand hurt for a hundred years.",
        "I broke my own tusk to use as a pen. Everybody gasped. It was very dramatic.",
        "People put me under big peepal trees by the river. Best seat in the whole village.",
        "Do you know why my ears are so big? So I can hear when somebody opens a box of sweets.",
        "I ride a mouse. Everybody laughs, and then they see how fast he is.",
        "People always say hello to me first before they start something. It's so polite.",
        "Avvai paati wrote a song just for me! I still know all the words.",
        "I like arugampul garlands best. It's just grass! But somebody picked it for me.",
        "Hold your ears, cross your arms, and sit down and up! Three times! It wakes up your brain. And it's funny.",
        "Psst! Mooshika says hello. He also says he took your pen.",
        "If you could have a trunk for one day, what would you pick up first?",
        "I tried to whisper with my trunk. It went PAAARP.",
        "What if clouds are just the sky's homework?",
        "I counted all the squares on your screen. Then I sneezed and lost my place.",
        "Being the god of new beginnings is the best job. Everything is always day one!" };

    public static readonly string[][] Fed = {
        new[] {
            "MODAK! You're the best person in the whole world!", "Mmmf. Hot jaggery. Mmmf. Don't talk to me. Talk to me!", "It's still warm! Did you make it? You made it. I'm telling everyone.",
            "One bite. Two bites. Gone. Where did it go?!", "I'm going to save this one for later. ...It's later now.", "The coconut inside is the treasure. I'm a treasure hunter.",
            "That was number twenty-one. That's my favourite number of modaks!", "Mooshika, look away. This is between me and the modak." },
        new[] {
            "Banana! I can peel it with my trunk. Watch!", "Peel goes in the bin. I'm a very good boy.", "It's shaped like a smile! I'm eating a smile!",
            "Mmm, the small sweet kind. Yelakki! You know the good ones.", "One for each hand, please. That's four.", "Banana first, then brain. That's the order.",
            "I gave Mooshika the end bit. He's thrilled.", "Hello? Hello? It's for you. It's a banana. Hehe!" },
        new[] {
            "Laddu! One for me, one for Mooshika... no, both for me.", "It's round like my tummy! We match!", "I found a cashew! I found a CASHEW!",
            "Crumbs on my shawl. Nobody saw. You saw. Shhh.", "Boondi laddu. The best kind of ball.", "I'm holding it up to the light. It's glowing. It's beautiful. It's gone.",
            "Can laddus be a vegetable? I'm asking for me.", "This one tastes like a festival!" } };

    public static readonly string[] Bless = {
        "Hehe, that tickles! Blessing for you: boop!", "I told the hard question to be nice to you!", "You're super clever. I checked. Twice!",
        "I pushed one obstacle away for you! It was heavy!", "High five! High five! High five! High five! That's all my hands.", "Boop back! With the trunk!",
        "That's my tummy! It's where I keep the whole universe. And lunch.", "May your pen never run out in the middle of a word!", "Blessing number one hundred and eight! That's a special one!",
        "Bless your brain, bless your pencil, bless your snack.", "Again! Do it again! I like it!", "I'm putting a good idea in your head. Wait for it... it's coming...",
        "You poked me and I felt BRAVE. Now you feel brave too.", "May the bus come exactly when you reach the stop!", "Careful, the crown is wobbly! Okay, I fixed it.",
        "I give you: patience! I had extra.", "May your mistakes be small ones, and funny later.", "Somebody is proud of you today. It's me. I'm the somebody.",
        "May you remember the thing you always forget!", "I listened to your worry and I ate it. It tasted like bitter gourd.", "One blessing, freshly made, still warm!",
        "May everything you begin today have a nice ending.", "You can press my nose for luck. It's a long nose. That's a lot of luck.", "Hehehe! Stop! No, don't stop!" };

    public static readonly string[] PlayStart = {
        "Yay yay yay! What are we playing?", "PLAYTIME! I've been sitting so nicely!", "Finally! My legs were asleep! Both of them!", "I was hoping you'd do that!",
        "Mooshika! Wake up! They're PLAYING!", "Can I go first? Can I? Can I?", "I've been practising. You're in trouble.", "Quick, quick, before somebody says homework!",
        "I'm bigger when I'm happy. Look!", "Okay! No crying if I win. That's a rule for me." };

    public static readonly string[] Ball = {
        "Caught it! With my TRUNK! Did you see?!", "Got it! Again! Again! Throw it again!", "I have four hands and I STILL used my trunk! Hehe!", "Boop! Mine! Okay, you can have it back.",
        "That one was high! I'm a goalkeeper!", "Easy peasy! Try a tricky one!", "Caught! The crowd goes wild! The crowd is Mooshika.", "Wait, is this your homework? ...Is it GOOD homework?",
        "I didn't even look! Okay, I looked a little.", "Trunk: one. Paper ball: zero.", "Hup! Safe! Nothing gets past me.", "Oof, good arm! Do you play cricket?" };

    public static readonly string[] RpsIWin = {
        "I won! Does the winner get a modak? I think that's the rule.", "Hehe! I peeked with my third eye. I'm joking! That's Appa's.", "Yay me! Do you want a hug? You look like you want a hug.",
        "I win! But you were SO close!", "My hand just knew!", "Winner winner laddu dinner!", "Again, again! You'll get me next time!", "I'm not showing off. This is just my face." };
    public static readonly string[] RpsYouWin = {
        "You won! Yay! I'm clapping with all my hands!", "Whaaat! How did you KNOW?", "Okay that one was a practice. ...No? Okay, you won.", "You beat a god! Put that in your diary!",
        "Good one! Murugan never lets me see him smile when he wins. You can smile!", "Best of three? Best of ten? Best of a hundred?", "You're too clever. I blessed you too much.", "Hmph! Hehe. I can't stay cross." };
    public static readonly string[] RpsDraw = {
        "Same same! We're twins!", "Jinx! You owe me a banana!", "Did you read my mind? What else is in there?", "Nobody won. So we BOTH get a snack.", "Again! Our hands are friends!", "Copycat! No, I'm the copycat!" };

    public static readonly string[] ChaseStart = {
        "Mooshika wants my modaks! Tap him before he runs off with one!", "Three modaks. One very naughty mouse. Protect them!", "He's got that look in his eye. Get ready!", "Guard the modaks! I believe in you!" };
    public static readonly string[] SneakStart = {
        "Hey! That's MY modak! Tap him, tap him!", "Thief! Tiny thief! Get him!", "Mooshika! Put! It! Down!", "I turned around for ONE second!", "He thinks we can't see him. We can see you, Mooshika!" };
    public static readonly string[] SneakCaught = {
        "You caught him! Okay, he can have a tiny one. He's my best friend.", "Got him! He says sorry. He doesn't mean it.", "Hehe! Mooshika, we talked about this!", "Busted! Look at his little face!",
        "He says he was 'just checking' it.", "Nice catch! He's going to sulk in my shawl now.", "He offered to split it. That's my modak, Mooshika!" };
    public static readonly string[] SneakAway = {
        "He got away! He's so fast. I taught him that.", "There goes my modak. Bye bye, modak.", "He'll be back. He always comes back. With crumbs.", "It's okay. I hid another one under my crown.", "He did a little victory dance! Did you see?!" };

    public static readonly string[] FocusStart = {
        "Okay! We both write. No peeking till we're done!", "Shhh. Serious face. This is my serious face.", "I'll do my epic, you do yours. Go!", "Pen ready? Water ready? Me ready? GO!",
        "I drew a curl at the top of our page. Now it'll go well.", "I'm on guard. Distractions, go AWAY!", "Big breath in... and out like a trunk... and start!", "I won't talk at all. Starting now. ...Now. ...Now." };
    public static readonly string[] FocusShh = {
        "Shhh! {0} min to go. You're doing it!", "No peeking! {0} min left!", "I'm writing! You write! {0} more min!", "{0} min. I'll still be here. Promise.", "Hehe, you poked me. Back to work! {0} min!", "Almost a snack! {0} min!" };
    public static readonly string[] FocusEnd = {
        "You did it you did it! I'm so proud! Snack now?", "FINISHED! Put the pen down! Hands up! Dance!", "We did a whole one! I wrote three verses and drew a fish.", "Ding ding ding! You earned a modak and a stretch!",
        "You didn't even give up in the middle! I was watching!", "All done! Go look at something far away. Your eyes did a lot.", "That was real work. I can tell. The air feels different.", "Hooray! Drink water, wiggle your toes, come back and brag to me." };

    // {n} = event, {d} = days left
    public static readonly string[] EventFar = {
        "Only {d} till {n}! I counted on my trunk!", "{d} until {n}. A little bit every day and it'll be easy peasy!", "{n} is in {d}. I drew a circle on my calendar. And an elephant.", "{d} to {n}! That's {d} of me cheering!",
        "I asked {n} to be nice to you. We have {d} to get ready.", "{d} left for {n}. What's one tiny thing we can do today?", "Tick tock, {d} till {n}. No panicking! I'm not panicking! Are you?", "{n}: {d}. You: amazing. That's the maths." };
    public static readonly string[] EventNext = {
        "{n} is TOMORROW! Sleep early, okay? Pinky promise!", "Tomorrow is {n}! Pack your bag now, then we can relax.", "One more sleep till {n}! I already picked your blessing. It's a big one.", "{n} tomorrow. You know more than you think. I peeked in your head." };
    public static readonly string[] EventToday = {
        "It's today! It's TODAY! {n}! Big blessing: BOOP!", "{n} day! I cleared the whole road. Go go go!", "Today is {n}. Start with the one you know. I'll be right on your shoulder.", "{n}! I broke a coconut for you this morning. It broke PERFECTLY.", "It's {n} today! Breathe in. Breathe out. You're ready." };
    public static readonly string[] EventVerdict = {
        "I'm crossing ALL my fingers for you. That's a lot of fingers!", "Whatever it says, I'm still going to be sitting right here. Okay?", "I can't look. You look. No, wait! Hold my hand first. Pick any hand.", "My tummy feels funny. Is yours? Let's be funny-tummy friends." };

    // ---- breaking a coconut: the thing in your way goes on the shell, and the shell gets smashed ----
    public static readonly string[] CocoAsk = {
        "Something in your way? Put it on the coconut. I'm really good at this part!", "This is my favourite! Tell the coconut what's bugging you.", "What's being a big mean obstacle today? Write it down!", "You name it, we smash it. That's the deal!" };
    public static readonly string[] CocoReady = {
        "Hold it to lift it up high... then let go!", "Up, up, up, and then THROW! Right on the stone!", "Lift it right up! Don't be gentle, it's a coconut!", "Ready? Hold... hoooold... and let go!" };
    public static readonly string[] CocoWeak = {
        "Boing! Hehe, it bounced! Hold it longer!", "Too soft! It thinks you're giving it a pat!", "The coconut is laughing at us. Higher!", "Nope! Lift it all the way up first!" };
    public static readonly string[] CocoNamed = { // when something was written on it
        "CRACK! Did you see that? \"{w}\" didn't stand a chance!", "SMASH! Bye bye, \"{w}\"! Out of our way!", "Into a hundred pieces! \"{w}\" is just bits now. Bits are easy.",
        "KRRRAK! That's what happens to \"{w}\" when there's two of us!", "Boom! \"{w}\" looked so big. Look how small the pieces are!", "It broke! \"{w}\" broke before you did. That's how it's supposed to go!" };
    public static readonly string[] CocoPlain = {
        "CRACK! Perfect! Right down the middle!", "SMASH! The road is clear! Go go go!", "Ooooh, good one! They heard that at the temple!", "KRRRAK! Coconut water EVERYWHERE! Hehe!", "Boom! That's a proper sidaru thengai!", "Into a hundred pieces! Every piece is a good luck piece!" };
    public static readonly string[] CocoAfter = {
        "Now, what's the teeny tiniest first step? Do that one. I'll hold the rest.", "Here, a piece for you. The sweet bit from the middle.", "I sweep up, you go do the thing. Teamwork!",
        "It might still be a bit hard. But now it knows we're not scared of it.", "Take a big breath with me. Hooooo! Better?", "And if it comes back, we have more coconuts. I have SO many coconuts.",
        "You can ask somebody for help with it too. That's not cheating. I have a mouse.", "Mooshika is collecting the pieces. He says thank you for the snack." };

    public static readonly string[] Updated = { "Ta-da! I'm a newer me! Same tummy.", "I went to get new clothes. Do I look different? I feel different!", "All updated! I didn't lose a single modak on the way.", "New version! Mooshika helped carry the boxes." };
    public static readonly string[] GoodNews = { "YAAAAY! I KNEW IT! I told EVERYONE! Even Mooshika!", "YES! YES YES YES! I'm doing my dance! This is my dance!", "I'm so happy my crown fell off! WELL DONE!" };
    public static readonly string[] BadNews = { "Oh. Come here, big hug. I have four arms, so it's a really big one.", "That hurts. I'm going to sit right next to you and we don't have to talk.", "I'm sorry. It doesn't change how brilliant you are. Not even a tiny bit." };
    public static readonly string[] Birthday = { "IT'S MY BIRTHDAY! VINAYAGAR CHATURTHI! Where's my kozhukattai?!", "Everybody is making modaks! For ME! I can smell ALL of them!", "You came to my birthday! That's the best present!" };
    public static readonly string[] Pongal = { "Pongalo Pongal! It's boiling over! Yaaay!", "Happy Pongal! Is that sugarcane? Can I hold it? I'll be careful!", "Say thank you to the sun! THANK YOU, SUN!" };
    public static readonly string[] NewYear = { "Happy New Year! Day one! My FAVOURITE kind of day!", "A whole new year! It still has the wrapper on!" };
    public static readonly string[] Puthandu = { "Puthandu vazthukkal! Did you see the mango and the flowers first thing?", "Happy Tamil New Year! I want the sweet bit of the mango pachadi. And the sour bit. All the bits." };
}
