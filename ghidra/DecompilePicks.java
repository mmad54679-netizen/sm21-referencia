// DecompilePicks.java - args: <picksFile> <outFile> [budgetSeconds]
// Appends results incrementally and writes leftovers to <picksFile>.todo
import ghidra.app.script.GhidraScript;
import ghidra.app.decompiler.*;
import ghidra.program.model.address.Address;
import ghidra.program.model.listing.Function;
import java.nio.file.*;
import java.io.*;
import java.util.*;

public class DecompilePicks extends GhidraScript {
    public void run() throws Exception {
        String[] args = getScriptArgs();
        String listPath = args[0];
        String outPath = args[1];
        long budgetMs = args.length > 2 ? Long.parseLong(args[2]) * 1000L : 80000L;
        List<String> lines = Files.readAllLines(Paths.get(listPath));
        DecompInterface dec = new DecompInterface();
        dec.setOptions(new DecompileOptions());
        dec.openProgram(currentProgram);
        long t0 = System.currentTimeMillis();
        BufferedWriter w = new BufferedWriter(new FileWriter(outPath, true));
        int ok = 0, fail = 0, done = 0;
        List<String> left = new ArrayList<>();
        for (int i = 0; i < lines.size(); i++) {
            String line = lines.get(i).trim();
            if (line.isEmpty()) continue;
            if (System.currentTimeMillis() - t0 > budgetMs) {
                left.addAll(lines.subList(i, lines.size()));
                Files.write(Paths.get(listPath + ".todo"), left);
                break;
            }
            done++;
            String[] parts = line.split("\\s+", 2);
            long off = Long.decode(parts[0]);
            String name = parts.length > 1 ? parts[1] : "?";
            Address addr = currentProgram.getAddressFactory().getDefaultAddressSpace().getAddress(off);
            Function f = getFunctionAt(addr);
            if (f == null) { try { f = createFunction(addr, name.replace("$$", "::")); } catch (Exception e) { } }
            if (f == null) {
                w.write("// " + name + " @ " + parts[0] + "  -- NO FUNCTION (no code at this address)\n\n");
                fail++; w.flush(); continue;
            }
            DecompileResults r = dec.decompileFunction(f, 90, monitor);
            if (r != null && r.decompileCompleted() && r.getDecompiledFunction() != null) {
                w.write("// ===== " + name + " @ " + parts[0] + " =====\n");
                w.write(r.getDecompiledFunction().getC());
                w.write("\n\n");
                ok++;
            } else {
                w.write("// " + name + " @ " + parts[0] + "  -- DECOMPILE FAILED\n\n");
                fail++;
            }
            w.flush();
            Files.write(Paths.get(listPath + ".todo"), lines.subList(i + 1, lines.size()));
        }
        w.close();
        Files.write(Paths.get(listPath + ".todo"), left);
        println("done=" + done + " ok=" + ok + " fail=" + fail + " left=" + left.size());
    }
}
