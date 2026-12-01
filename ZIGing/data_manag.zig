const std = @import("std");

pub fn main(init: std.process.Init) !void {
    const io = init.io;
    var buffer: [512]u8 = undefined;
    var writer = std.Io.File.stdout().writer(io, &buffer);
    const stdout = &writer.interface;

    try stdout.print("\x1b[2J\x1b[H", .{});
    try stdout.print("\x1b[5;10H\x1b[32mZig Editor!\x1b[0m\n", .{});

    try stdout.flush();
}
