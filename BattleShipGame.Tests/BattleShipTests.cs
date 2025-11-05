using AwesomeAssertions;

namespace BattleShipGame.Tests;

public class BattleShipTests
{
    private readonly BattleShip _battleShipWithOneCannon = new([new Ship(0, 0)]);

    [Fact]
    public void Si_CreoUnJuegoDeBattleShip_Debe_TenerUnTableroDe_10_x_10()
    {
        _battleShipWithOneCannon.IsLength(10, 10).Should().BeTrue();
    }

    [Theory]
    [InlineData(11, 10)]
    [InlineData(-1, 10)]
    [InlineData(10, 11)]
    [InlineData(10, -1)]
    [InlineData(-2, -2)]
    [InlineData(20, 20)]
    public void Si_InicioUnBattleShip_NoDebe_TenerUnTableroConLongitudesIncorrectas(int dimensionX, int dimensionY)
    {
        _battleShipWithOneCannon.IsLength(dimensionX, dimensionY).Should().BeFalse();
    }

    [Fact]
    public void Si_AgregoUnCañoneroEn0_0_Debe_EstarEn0_0()
    {
        _battleShipWithOneCannon.IsShipAt(0, 0).Should().BeTrue();
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 0)]
    [InlineData(5, 5)]
    public void Si_AgregoUnCañoneroEn0_0_NoDebe_EstarEn0_1(int coordX, int coordY)
    {
        _battleShipWithOneCannon.IsShipAt(coordX, coordY).Should().BeFalse();
    }

    [Fact]
    public void Si_InicioElJuegoCon5Barcos_Debe_GenerarUnaExcepcion()
    {
        var caller = () => new BattleShip([
            new Ship(0, 0),
            new Ship(0, 1),
            new Ship(0, 2),
            new Ship(0, 3),
            new Ship(0, 4)
        ]);

        caller.Should().ThrowExactly<ArgumentException>().WithMessage("No puede agregar más de 4 barcos");
    }

    [Fact]
    public void Si_InicioElJuegoConDosBarcosEnLaMismaPosicion_Debe_GenerarUnaExcepcion()
    {
        var caller = () => new BattleShip([new Ship(0, 0), new Ship(0, 0)]);

        caller.Should().ThrowExactly<ArgumentException>()
            .WithMessage("No puede agregar dos barcos en la misma posición");
    }
}

public record Ship(int CoordX, int CoordY);

public class BattleShip
{
    private readonly List<Ship> _ships;


    public BattleShip(List<Ship> ships)
    {
        var shipsGroupedByCoords = ships.GroupBy(ship => new { ship.CoordX, ship.CoordY })
            .Select(group => new { Coords = group.Key, Count = group.Count() });

        if (shipsGroupedByCoords.Any(shipGrouped => shipGrouped.Count > 1))
            throw new ArgumentException("No puede agregar dos barcos en la misma posición");

        if (ships.Count == 5)
            throw new ArgumentException("No puede agregar más de 4 barcos");
        
        
        

        _ships = ships;
    }


    public bool IsLength(int dimensionX, int dimensionY) => dimensionX == 10 && dimensionY == 10;

    public bool IsShipAt(int coordX, int coordY) => _ships.Any(ship => ship.CoordX == coordX && ship.CoordY == coordY);
}