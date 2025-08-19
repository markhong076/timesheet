import { useParams } from 'react-router-dom';
import { useAddItem, useDeleteItem, useTimesheet } from '../hooks/useApi';
import { useState } from 'react';

export default function TimesheetDetailPage() {
    const { id = '' } = useParams();
    const ts = useTimesheet(id, true);
    const addItem = useAddItem(id);
    const delItem = useDeleteItem(id);

    const [workDate, setWorkDate] = useState('');
    const [minutes, setMinutes] = useState<number>(60);
    const [notes, setNotes] = useState('');

    if (ts.isLoading) return <div className="p-4">Loading…</div>;
    if (ts.isError || !ts.data) return <div className="p-4 text-red-600">Failed to load timesheet.</div>;

    return (
        <div className="max-w-2xl mx-auto p-4 space-y-4">
            <h1 className="text-2xl font-semibold">Timesheet</h1>
            <div className="border p-3 rounded">
                <div className="font-medium">{ts.data.description || '(no description)'}</div>
                <div className="text-sm text-gray-600">Rate ${ts.data.rate} • Minutes {ts.data.totalTimeMinutes} • Cost ${ts.data.totalCost.toFixed(2)}</div>
            </div>

            <div className="space-y-2 border p-3 rounded">
                <h2 className="font-medium">Add line item</h2>
                <input type="date" className="border p-2 w-full" value={workDate} onChange={e=>setWorkDate(e.target.value)} />
                <input type="number" className="border p-2 w-full" placeholder="Minutes" value={minutes} onChange={e=>setMinutes(parseInt(e.target.value))} />
                <input className="border p-2 w-full" placeholder="Notes" value={notes} onChange={e=>setNotes(e.target.value)} />
                <button className="bg-black text-white px-4 py-2 rounded" onClick={()=> addItem.mutate({ workDate, minutes, notes })}>
                Add
                </button>
                {addItem.isError && <p className="text-red-600">{(addItem.error as Error).message}</p>}
            </div>

            <div className="space-y-2">
                <h2 className="font-medium">Items</h2>
                {!ts.data.items?.length && <p className="text-gray-600">No items yet.</p>}
                {ts.data.items?.map(i => (
                    <div key={i.id} className="border p-3 rounded flex items-center justify-between">
                        <div>
                            <div className="font-medium">{i.workDate} — {i.minutes} min</div>
                            {i.notes && <div className="text-sm text-gray-600">{i.notes}</div>}
                        </div>
                        <button className="text-red-600" onClick={()=> delItem.mutate(i.id)}>Delete</button>
                    </div>
                ))}
            </div>
        </div>
    );
}