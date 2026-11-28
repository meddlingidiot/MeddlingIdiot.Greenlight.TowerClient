using Greenlight.TowerClient;

namespace Greenlight.TowerClient.UnitTests;

/// <summary>
/// The building site getting out of the mouse's way. The window only reads the cursor and multiplies;
/// what is worth pinning down is that the fade goes all the way, stops there, and that the
/// option being off really does mean the site never moves.
/// </summary>
public class HoverFadeTests
{
    private static readonly TimeSpan Frame = TimeSpan.FromMilliseconds(16);

    private static HoverFade FadedOut()
    {
        var fade = new HoverFade();
        fade.Advance(enabled: true, mouseOver: true, HoverFade.Duration);
        return fade;
    }

    [Fact]
    public void Starts_fully_there()
    {
        Assert.Equal(1, new HoverFade().Value);
    }

    [Fact]
    public void Switched_off_the_mouse_changes_nothing()
    {
        var fade = new HoverFade();

        Assert.False(fade.Advance(enabled: false, mouseOver: true, TimeSpan.FromSeconds(5)));
        Assert.Equal(1, fade.Value);
    }

    [Fact]
    public void Mouse_elsewhere_changes_nothing()
    {
        var fade = new HoverFade();

        Assert.False(fade.Advance(enabled: true, mouseOver: false, Frame));
        Assert.Equal(1, fade.Value);
    }

    [Fact]
    public void Fades_gradually_rather_than_all_at_once()
    {
        var fade = new HoverFade();

        Assert.True(fade.Advance(enabled: true, mouseOver: true, Frame));
        Assert.InRange(fade.Value, HoverFade.FadedTo + 0.01, 0.99);
    }

    [Fact]
    public void Reaches_faded_within_its_duration_and_stops_there()
    {
        var fade = new HoverFade();
        for (var t = TimeSpan.Zero; t < HoverFade.Duration + Frame; t += Frame)
            fade.Advance(enabled: true, mouseOver: true, Frame);

        Assert.Equal(HoverFade.FadedTo, fade.Value, precision: 6);
        Assert.False(fade.Advance(enabled: true, mouseOver: true, Frame));
    }

    [Fact]
    public void A_long_frame_finishes_the_fade_without_overshooting()
    {
        var fade = new HoverFade();

        fade.Advance(enabled: true, mouseOver: true, TimeSpan.FromSeconds(30));

        Assert.Equal(HoverFade.FadedTo, fade.Value, precision: 6);
    }

    [Fact]
    public void Comes_back_when_the_mouse_leaves()
    {
        var fade = FadedOut();

        fade.Advance(enabled: true, mouseOver: false, HoverFade.Duration);

        Assert.Equal(1, fade.Value, precision: 6);
    }

    [Fact]
    public void Comes_back_when_the_option_is_switched_off_mid_hover()
    {
        var fade = FadedOut();

        fade.Advance(enabled: false, mouseOver: true, HoverFade.Duration);

        Assert.Equal(1, fade.Value, precision: 6);
    }

    [Fact]
    public void A_backwards_clock_moves_nothing()
    {
        var fade = new HoverFade();

        fade.Advance(enabled: true, mouseOver: true, TimeSpan.FromMilliseconds(-50));

        Assert.Equal(1, fade.Value);
    }

    [Theory]
    [InlineData(100, 500, true)]    // top-left corner is on it
    [InlineData(349, 749, true)]    // last pixel in
    [InlineData(350, 600, false)]   // right edge is outside
    [InlineData(200, 750, false)]   // bottom edge is outside
    [InlineData(99, 600, false)]
    [InlineData(200, 499, false)]
    public void The_site_contains_only_its_own_pixels(int x, int y, bool inside)
    {
        var site = new PixelBounds(100, 500, 250, 250);

        Assert.Equal(inside, site.Contains(x, y));
    }
}
