const std = @import("std");

pub fn main(init: std.process.Init) !void {
    const io = init.io;

    var buffer: [64]u8 = undefined;
    var writer = std.Io.File.stdout().writer(io, &buffer);
    const stdout = &writer.interface;
    defer stdout.flush() catch {};

    try stdout.print("First line\n", .{});
    try stdout.print("Second line\n", .{});

    // Spy on the buffer via std.debug.print (stderr) so we don't alias stdout's buffer!
    std.debug.print("[SPY BEFORE FLUSH] Queued bytes: {}/64\n", .{stdout.end});
    std.debug.print("[SPY BEFORE FLUSH] Content in RAM:\n---\n{s}---\n", .{stdout.buffer[0..stdout.end]});

    // 2. Flush pushes the queued bytes out to the terminal and resets `stdout.end` to 0
    try stdout.flush();

    std.debug.print("[SPY AFTER FLUSH] Queued bytes: {}/64\n", .{stdout.end});

    // 3. Auto-flush test: What happens when we write MORE than 64 bytes?
    try stdout.print("Now let's write a really long sentence that easily exceeds 64 bytes total!\n", .{});
    std.debug.print("[SPY AFTER OVERFLOW] Queued bytes left in buffer: {}/64\n", .{stdout.end});
}
