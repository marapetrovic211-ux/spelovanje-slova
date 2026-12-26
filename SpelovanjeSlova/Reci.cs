// SPDX-License-Identifier: GPL-3.0-or-later
namespace SpelovanjeSlova;

// Jedna reč: naziv, putanja do slike i prevod na srpski
public record Rec(string Naziv, string Slika, string Prevod);

public static class Reci
{
    // Rečnik: slovo -> niz reči koje počinju tim slovom
    public static readonly Dictionary<char, Rec[]> PoSlovu = new()
    {
        ['A'] =
        [
            new("Apple", "/images/apple.svg", "Jabuka"),
            new("Ant", "/images/ant.svg", "Mrav"),
            new("Airplane", "/images/airplane.svg", "Avion"),
            new("Alligator", "/images/alligator.svg", "Aligator"),
            new("Avocado", "/images/avocado.svg", "Avokado"),
        ],
        ['B'] =
        [
            new("Ball", "/images/ball.svg", "Lopta"),
            new("Banana", "/images/banana.svg", "Banana"),
            new("Bear", "/images/bear.svg", "Medved"),
            new("Book", "/images/book.svg", "Knjiga"),
        ],
        ['C'] =
        [
            new("Cat", "/images/cat.svg", "Mačka"),
            new("Car", "/images/car.svg", "Auto"),
            new("Cake", "/images/cake.svg", "Torta"),
            new("Cow", "/images/cow.svg", "Krava"),
        ],
        ['D'] =
        [
            new("Dog", "/images/dog.svg", "Pas"),
            new("Duck", "/images/duck.svg", "Patka"),
            new("Door", "/images/door.svg", "Vrata"),
            new("Drum", "/images/drum.svg", "Bubanj"),
        ],
        ['E'] =
        [
            new("Elephant", "/images/elephant.svg", "Slon"),
            new("Egg", "/images/egg.svg", "Jaje"),
            new("Eagle", "/images/eagle.svg", "Orao"),
            new("Ear", "/images/ear.svg", "Uvo"),
        ],
        ['F'] =
        [
            new("Fish", "/images/fish.svg", "Riba"),
            new("Frog", "/images/frog.svg", "Žaba"),
            new("Flower", "/images/flower.svg", "Cvet"),
            new("Fox", "/images/fox.svg", "Lisica"),
        ],
        ['G'] =
        [
            new("Giraffe", "/images/giraffe.svg", "Žirafa"),
            new("Grapes", "/images/grapes.svg", "Grožđe"),
            new("Guitar", "/images/guitar.svg", "Gitara"),
            new("Gift", "/images/gift.svg", "Poklon"),
        ],
        ['H'] =
        [
            new("House", "/images/house.svg", "Kuća"),
            new("Horse", "/images/horse.svg", "Konj"),
            new("Hat", "/images/hat.svg", "Šešir"),
            new("Heart", "/images/heart.svg", "Srce"),
        ],
        ['I'] =
        [
            new("Ice", "/images/ice.svg", "Led"),
            new("Island", "/images/island.svg", "Ostrvo"),
            new("Insect", "/images/insect.svg", "Insekt"),
            new("Ivy", "/images/ivy.svg", "Bršljan"),
        ],
        ['J'] =
        [
            new("Juice", "/images/juice.svg", "Sok"),
            new("Jeans", "/images/jeans.svg", "Farmerke"),
            new("Jellyfish", "/images/jellyfish.svg", "Meduza"),
            new("Jar", "/images/jar.svg", "Tegla"),
        ],
        ['K'] =
        [
            new("Key", "/images/key.svg", "Ključ"),
            new("Kite", "/images/kite.svg", "Zmaj"),
            new("Koala", "/images/koala.svg", "Koala"),
            new("Kangaroo", "/images/kangaroo.svg", "Kengur"),
        ],
        ['L'] =
        [
            new("Lion", "/images/lion.svg", "Lav"),
            new("Lemon", "/images/lemon.svg", "Limun"),
            new("Leaf", "/images/leaf.svg", "List"),
            new("Lamp", "/images/lamp.svg", "Lampa"),
        ],
        ['M'] =
        [
            new("Monkey", "/images/monkey.svg", "Majmun"),
            new("Moon", "/images/moon.svg", "Mesec"),
            new("Mouse", "/images/mouse.svg", "Miš"),
            new("Mushroom", "/images/mushroom.svg", "Pečurka"),
        ],
        ['N'] =
        [
            new("Nose", "/images/nose.svg", "Nos"),
            new("Nest", "/images/nest.svg", "Gnezdo"),
            new("Notebook", "/images/notebook.svg", "Sveska"),
            new("Nut", "/images/nut.svg", "Orah"),
        ],
        ['O'] =
        [
            new("Orange", "/images/orange.svg", "Pomorandža"),
            new("Owl", "/images/owl.svg", "Sova"),
            new("Octopus", "/images/octopus.svg", "Hobotnica"),
            new("Onion", "/images/onion.svg", "Luk"),
        ],
        ['P'] =
        [
            new("Penguin", "/images/penguin.svg", "Pingvin"),
            new("Pig", "/images/pig.svg", "Svinja"),
            new("Pizza", "/images/pizza.svg", "Pica"),
            new("Pencil", "/images/pencil.svg", "Olovka"),
        ],
        ['Q'] =
        [
            new("Queen", "/images/queen.svg", "Kraljica"),
            new("Question", "/images/question.svg", "Pitanje"),
            new("Quiet", "/images/quiet.svg", "Tiho"),
            new("Quarter", "/images/quarter.svg", "Novčić"),
        ],
        ['R'] =
        [
            new("Rabbit", "/images/rabbit.svg", "Zec"),
            new("Rocket", "/images/rocket.svg", "Raketa"),
            new("Rainbow", "/images/rainbow.svg", "Duga"),
            new("Robot", "/images/robot.svg", "Robot"),
        ],
        ['S'] =
        [
            new("Sun", "/images/sun.svg", "Sunce"),
            new("Star", "/images/star.svg", "Zvezda"),
            new("Snake", "/images/snake.svg", "Zmija"),
            new("Strawberry", "/images/strawberry.svg", "Jagoda"),
        ],
        ['T'] =
        [
            new("Tiger", "/images/tiger.svg", "Tigar"),
            new("Tree", "/images/tree.svg", "Drvo"),
            new("Train", "/images/train.svg", "Voz"),
            new("Turtle", "/images/turtle.svg", "Kornjača"),
        ],
        ['U'] =
        [
            new("Umbrella", "/images/umbrella.svg", "Kišobran"),
            new("Unicorn", "/images/unicorn.svg", "Jednorog"),
            new("Up", "/images/up.svg", "Gore"),
            new("UFO", "/images/ufo.svg", "NLO"),
        ],
        ['V'] =
        [
            new("Violin", "/images/violin.svg", "Violina"),
            new("Volcano", "/images/volcano.svg", "Vulkan"),
            new("Van", "/images/van.svg", "Kombi"),
            new("Vest", "/images/vest.svg", "Prsluk"),
        ],
        ['W'] =
        [
            new("Whale", "/images/whale.svg", "Kit"),
            new("Watermelon", "/images/watermelon.svg", "Lubenica"),
            new("Watch", "/images/watch.svg", "Sat"),
            new("Wolf", "/images/wolf.svg", "Vuk"),
        ],
        ['X'] =
        [
            new("X-ray", "/images/x-ray.svg", "Rendgen"),
            new("Xylophone", "/images/xylophone.svg", "Ksilofon"),
        ],
        ['Y'] =
        [
            new("Yo-yo", "/images/yo-yo.svg", "Jo-jo"),
            new("Yarn", "/images/yarn.svg", "Vunica"),
            new("Yacht", "/images/yacht.svg", "Jahta"),
        ],
        ['Z'] =
        [
            new("Zebra", "/images/zebra.svg", "Zebra"),
            new("Zero", "/images/zero.svg", "Nula"),
            new("Zombie", "/images/zombie.svg", "Zombi"),
        ],
    };
}
