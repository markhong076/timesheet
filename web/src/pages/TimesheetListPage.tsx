// web/src/pages/TimesheetListPage.tsx
import { useState } from "react";
import { Link } from "react-router-dom";
import { useQueryClient } from "@tanstack/react-query";
import { useMyTimesheets, useCreateTimesheet } from "../hooks/useApi";
import { useAuth } from "../auth";

export default function TimesheetListPage() {
  const qc = useQueryClient();
  const { auth } = useAuth();
  const list = useMyTimesheets();

  const [description, setDescription] = useState("");
  const [rate, setRate] = useState<number>(125);

  const createTs = useCreateTimesheet();

  const handleCreate = async () => {
    if (!auth.user) return;
    try {
      await createTs.mutateAsync({ userId: auth.user.id, description, rate });
      setDescription("");
      setRate(125);
      await qc.invalidateQueries({ queryKey: ["timesheets", "my", auth.user.id] });
    } catch (e) {
      // error surfaced below
      console.error(e);
    }
  };

  if (!auth.user) {
    return (
      <div className="max-w-xl mx-auto p-4 space-y-3">
        <h1 className="text-2xl font-semibold">Timesheets</h1>
        <p className="text-gray-700">
          Please <Link className="underline" to="/signin">sign in</Link> to view your timesheets.
        </p>
      </div>
    );
  }

  return (
    <div className="max-w-2xl mx-auto p-4 space-y-4">
      <h1 className="text-2xl font-semibold">My Timesheets</h1>

      <div className="space-y-2 border p-3 rounded">
        <h2 className="font-medium">Create timesheet</h2>
        <input
          className="border p-2 w-full"
          placeholder="Description"
          value={description}
          onChange={(e) => setDescription(e.target.value)}
        />
        <input
          className="border p-2 w-full"
          type="number"
          placeholder="Rate"
          value={Number.isFinite(rate) ? rate : 0}
          onChange={(e) => setRate(parseFloat(e.target.value))}
        />
        <button
          className="bg-black text-white px-4 py-2 rounded disabled:opacity-60"
          onClick={handleCreate}
          disabled={createTs.isPending}
        >
          {createTs.isPending ? "Creating..." : "Create"}
        </button>
        {createTs.isError && (
          <p className="text-red-600">{(createTs.error as Error).message}</p>
        )}
      </div>

      <div className="space-y-2">
        <h2 className="font-medium">Your timesheets</h2>
        {list.isLoading && <p>Loading…</p>}
        {list.isError && (
          <p className="text-red-600">Failed to load timesheets.</p>
        )}
        {!list.isLoading && !list.data?.length && (
          <p className="text-gray-600">No timesheets yet.</p>
        )}
        {list.data?.map((ts) => (
          <Link
            key={ts.id}
            className="block border p-3 rounded hover:bg-gray-50"
            to={`/timesheets/${ts.id}`}
          >
            <div className="font-medium">
              {ts.description || "(no description)"}
            </div>
            <div className="text-sm text-gray-600">
              Rate ${ts.rate} • Minutes {ts.totalTimeMinutes} • Cost $
              {ts.totalCost.toFixed(2)}
            </div>
          </Link>
        ))}
      </div>
    </div>
  );
}
