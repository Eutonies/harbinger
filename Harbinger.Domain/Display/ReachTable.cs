using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;

using Harbinger.Domain.Model;
using Harbinger.Domain.Util;

namespace Harbinger.Domain.Display;

public record ReachTable
{

    public ReachTable(ReachBox[] boxes) 
    {
        _allBoxes = boxes
            .OrderBy(_ => _.Link.Coordinate.X)
            .ThenBy(_ => _.Link.Coordinate.Y)
            .ToArray();
        _inputFrame = _allBoxes
            .Select(_ => _.Link)
            .ExtremesFromContained()
            .Frame();
        _upperLeftCorner = _inputFrame.TopLeft;
        _widthInPixels = _inputFrame.Width;
        _heightInPixels = _inputFrame.Height;
        var groupedBoxes = _allBoxes
            .GroupBy(_ => _.Link.ColumnIndex);
        _noOfColumns = groupedBoxes.Count();
        _noOfRows = groupedBoxes.Max(_ => _.Count());
        _pixelsPerSquareWidth = _widthInPixels / _noOfColumns;
        _pixelsPerSquareHeight = _heightInPixels / _noOfRows;
        _entries = new ReachTableEntry[_noOfRows, _noOfColumns];
        LayoutEntries();
        DistributeReachBoxes();
    }

    private ReachTableEntry this[XY xy] => (xy - _upperLeftCorner)
        .Pipe(sh => this[sh.X / _pixelsPerSquareWidth, sh.Y / _pixelsPerSquareHeight]);

    private ReachTableEntry this[int rowNo, int colNo] => Option.Some(rowNo)
        .Where(_ => _ < _noOfRows && _ >= 0)
        .OrElse(_noOfRows - 1)
        .Pipe(row => Option.Some(colNo)
            .Where(_ => _ < _noOfColumns && _ >= 0)
            .OrElse(_noOfColumns - 1)
            .Pipe(col => _entries[row, col])
        );

    public void DistributeImagePixels(HarIm image)
    {
        var state = new ActionState();
        DoTimed(() =>
        {
            var pixels = image.Pixels;
            var totalCount = pixels.Count;
            var onePercent = totalCount / 100;
            foreach(var (pix, indx) in pixels.ZipWithIndex())
            {
                if (indx > 100 && (indx % onePercent == 0))
                    state.Update($"  distributed: {((indx.ToDecimal() / totalCount.ToDecimal()) * 100m).ToString("N2")}% of the pixels");
                var entry = this[pix.Coordinate];
                entry.Distribute(pix);
            }
        }, state: state);
    }



    private void DistributeReachBoxes()
    {
        DoTimed(() =>
        {
            foreach (var box in _allBoxes)
            {
                var addedTo = new HashSet<ulong>();
                var corners = box.AllCorners;
                foreach (var xy in corners)
                {
                    var entry = this[xy];
                    if (addedTo.Contains(entry.Id))
                        continue;
                    entry.Add(box);
                    addedTo.Add(entry.Id);
                }
            }

        });
    }

    private void LayoutEntries()
    {
        DoTimed(() =>
        {
            for (var rowNo = 0; rowNo < _noOfRows; rowNo++)
            {
                for (var colNo = 0; colNo < _noOfColumns; colNo++)
                {
                    var newEntry = new ReachTableEntry(ColumnNo: colNo, RowNo: rowNo);
                    var someEntry = Option.Some(newEntry);
                    _entries[rowNo, colNo] = newEntry;
                    if (colNo > 0)
                        _entries[rowNo, colNo - 1].Right = someEntry;
                    if (rowNo > 0)
                        _entries[rowNo - 1, colNo].Down = someEntry;
                }
            }

        });
    }

    private void DoTimed(Action toDo, ActionState? state = null, [CallerMemberName] string? caller = null)
    {
        var stopTokenSource = Option.From(state).Map(_ =>  new CancellationTokenSource());
        var sw = Stopwatch.StartNew();
        foreach (var stopTop in stopTokenSource)
        {
            _ = Task.Run(async () =>
            {
                while (!stopTop.IsCancellationRequested)
                {
                    await Task.Delay(10_000, stopTop.Token);
                    if(state != null)
                    {
                        foreach(var upd in state.LastUpdate)
                        {
                            var elapsed = sw.Elapsed;
                            Console.WriteLine($"After {elapsed.TotalSeconds.ToString("N2")} doing: {caller} status is: {upd}");
                        }
                    }
                }
            });
        }
        try
        {
            toDo();
            sw.Stop();
            Console.WriteLine($"Doing {caller} took a total of {sw.Elapsed.TotalSeconds.ToString("N2")}");
        }
        finally
        {
            sw.Stop();
            foreach(var src in stopTokenSource)
                src.Cancel();
        }
    }

    private readonly XY _upperLeftCorner;
    private readonly HarFram _inputFrame;
    private readonly int _widthInPixels;
    private readonly int _heightInPixels;
    private readonly int _noOfColumns;
    private readonly int _noOfRows;
    private readonly int _pixelsPerSquareWidth;
    private readonly int _pixelsPerSquareHeight;

    private readonly ReachBox[] _allBoxes;

    private readonly ReachTableEntry[,] _entries;


    private record ActionState
    {

        private Option<string> _lastUpdate = Option.None<string>();
        public Option<string> LastUpdate => _lastUpdate;

        public void Update(string str) => _lastUpdate = Option.Some(str);

    }

}


public record ReachTableEntry(int ColumnNo, int RowNo)
{
    public readonly ulong Id = (((ulong)ColumnNo) << 32) ^ (((ulong)RowNo) << 32);

    private List<ReachBox> _reachBoxes = new List<ReachBox>();

    public void Add(ReachBox box) => _reachBoxes.Add(box); 

    public void Distribute(HarImPix pix)
    {
        foreach(var box in _reachBoxes)
        {
            if(box.ContainsCoordinate(pix.Coordinate))
            {
                box.Add(pix.Coordinate, pix.Color);
                return;
            }
        }
    }

    private Option<ReachTableEntry> _up = Option.None<ReachTableEntry>();
    public Option<ReachTableEntry> Up { 
        get => _up; 
        set
        {
            _up = value;
            foreach(var oth in value)
            {
                oth._down = Option.Some(this);
            }
        }
    }
    private Option<ReachTableEntry> _down = Option.None<ReachTableEntry>();
    public Option<ReachTableEntry> Down {
        get => _down;
        set
        {
            _down = value;
            foreach (var oth in value)
            {
                oth._up = Option.Some(this);
            }
        }

    }
    private Option<ReachTableEntry> _left = Option.None<ReachTableEntry>();
    public Option<ReachTableEntry> Left
    {
        get => _left;
        set
        {
            _left = value;
            foreach (var oth in value)
            {
                oth._right = Option.Some(this);
            }
        }
    }
    private Option<ReachTableEntry> _right = Option.None<ReachTableEntry>();
    public Option<ReachTableEntry> Right {
        get => _right;
        set
        {
            _right = value;
            foreach (var oth in value)
            {
                oth._left = Option.Some(this);
            }
        }

    }

}